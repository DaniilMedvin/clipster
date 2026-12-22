using Clipster.Core.Clips;
using Clipster.Tests.Storage;

namespace Clipster.Tests.Clips;

public sealed class ClipHistoryTests : IDisposable
{
    private static readonly DateTimeOffset Now = new(2026, 12, 21, 12, 0, 0, TimeSpan.Zero);

    private readonly TestDatabase _database = new();

    public void Dispose()
    {
        _database.Dispose();
    }

    [Fact]
    public async Task TryAddAsync_NewText_AddsOnTop()
    {
        ClipHistory history = _database.OpenHistory();
        await history.TryAddAsync("first", Now);

        bool isAdded = await history.TryAddAsync("second", Now.AddSeconds(1));

        Assert.True(isAdded);
        Assert.Equal(["second", "first"], history.Clips.Select(c => c.Text));
    }

    [Fact]
    public async Task TryAddAsync_SameTextTwiceInRow_SavesOnce()
    {
        ClipHistory history = _database.OpenHistory();
        await history.TryAddAsync("same", Now);

        bool isAdded = await history.TryAddAsync("same", Now.AddSeconds(1));

        Assert.False(isAdded);
        Assert.Single(history.Clips);
    }

    [Fact]
    public async Task TryAddAsync_SameTextNotInRow_SavesAgain()
    {
        ClipHistory history = _database.OpenHistory();
        await history.TryAddAsync("a", Now);
        await history.TryAddAsync("b", Now);

        bool isAdded = await history.TryAddAsync("a", Now);

        Assert.True(isAdded);
        Assert.Equal(["a", "b", "a"], history.Clips.Select(c => c.Text));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   \n")]
    public async Task TryAddAsync_EmptyText_Skips(string? text)
    {
        ClipHistory history = _database.OpenHistory();

        bool isAdded = await history.TryAddAsync(text, Now);

        Assert.False(isAdded);
        Assert.Empty(history.Clips);
    }

    [Fact]
    public async Task TryAddAsync_NewText_KeepsCopiedAt()
    {
        ClipHistory history = _database.OpenHistory();

        await history.TryAddAsync("text", Now);

        Assert.Equal(Now, history.Clips[0].CopiedAt);
    }

    [Fact]
    public async Task TryAddAsync_AfterRestart_KeepsHistory()
    {
        ClipHistory history = _database.OpenHistory();
        await history.TryAddAsync("first", Now);
        await history.TryAddAsync("second", Now);

        ClipHistory reopened = _database.OpenHistory();

        Assert.Equal(["second", "first"], reopened.Clips.Select(c => c.Text));
        Assert.Equal(Now, reopened.Clips[0].CopiedAt);
    }

    [Fact]
    public async Task TryAddAsync_SameTextAfterRestart_Skips()
    {
        await _database.OpenHistory().TryAddAsync("same", Now);

        bool isAdded = await _database.OpenHistory().TryAddAsync("same", Now);

        Assert.False(isAdded);
    }

    [Fact]
    public async Task TryAddAsync_OverLimit_DeletesOldestButKeepsPinned()
    {
        await _database.Repository.AddAsync(new Clip { Text = "pinned", CopiedAt = Now, IsPinned = true });
        ClipHistory history = _database.OpenHistory();

        for (int i = 0; i <= ClipHistory.HistoryLimit; i++)
        {
            await history.TryAddAsync($"clip {i}", Now);
        }

        IEnumerable<string> savedTexts = _database.OpenHistory().Clips.Select(c => c.Text);
        Assert.Equal(ClipHistory.HistoryLimit + 1, history.Clips.Count);
        Assert.Equal(history.Clips.Select(c => c.Text), savedTexts);
        Assert.Contains("pinned", savedTexts);
        Assert.DoesNotContain("clip 0", savedTexts);
    }

    [Theory]
    [InlineData("ПРИВЕТ", new[] { "Привет, мир" })]
    [InlineData(" git ", new[] { "git push", "git pull" })]
    [InlineData("", new[] { "Привет, мир", "git push", "git pull" })]
    [InlineData("нет такого", new string[0])]
    public async Task Search_Text_FindsIgnoringCaseAndOuterSpaces(string searchText, string[] expected)
    {
        ClipHistory history = _database.OpenHistory();
        await history.TryAddAsync("git pull", Now);
        await history.TryAddAsync("git push", Now);
        await history.TryAddAsync("Привет, мир", Now);

        IReadOnlyList<Clip> found = history.Search(searchText);

        Assert.Equal(expected, found.Select(c => c.Text));
    }

    [Fact]
    public async Task TogglePinAsync_OldClip_MovesAboveNewOnesAndSurvivesRestart()
    {
        ClipHistory history = await OpenHistoryWithAsync("a", "b", "c");

        await history.TogglePinAsync(history.Clips[2]);
        await history.TryAddAsync("d", Now);

        string[] expected = ["a", "d", "c", "b"];
        Assert.True(history.Clips[0].IsPinned);
        Assert.Equal(expected, history.Clips.Select(c => c.Text));
        Assert.Equal(expected, _database.OpenHistory().Clips.Select(c => c.Text));
    }

    [Fact]
    public async Task TogglePinAsync_Twice_ReturnsClipToItsPlace()
    {
        ClipHistory history = await OpenHistoryWithAsync("a", "b", "c");

        await history.TogglePinAsync(history.Clips[1]);
        await history.TogglePinAsync(history.Clips[0]);

        Assert.Equal(["c", "b", "a"], history.Clips.Select(c => c.Text));
    }

    [Fact]
    public async Task TryAddAsync_LastCopiedTextWithPinnedAbove_Skips()
    {
        ClipHistory history = await OpenHistoryWithAsync("pinned", "last");
        await history.TogglePinAsync(history.Clips[1]);

        Assert.False(await history.TryAddAsync("last", Now));
        Assert.False(await _database.OpenHistory().TryAddAsync("last", Now));
    }

    [Fact]
    public async Task DeleteAsync_ClipStillInClipboard_DoesNotComeBack()
    {
        ClipHistory history = await OpenHistoryWithAsync("a", "b");

        await history.DeleteAsync(history.Clips[0]);
        await history.TryAddAsync("b", Now);

        Assert.Equal(["a"], history.Clips.Select(c => c.Text));
        Assert.Equal(["a"], _database.OpenHistory().Clips.Select(c => c.Text));
    }

    [Fact]
    public async Task EditTextAsync_NewText_ReplacesInPlaceAndSurvivesRestart()
    {
        ClipHistory history = await OpenHistoryWithAsync("a", "b", "c");

        await history.EditTextAsync(history.Clips[1], "edited");

        Assert.Equal(["c", "edited", "a"], history.Clips.Select(c => c.Text));
        Assert.Equal(["c", "edited", "a"], _database.OpenHistory().Clips.Select(c => c.Text));
    }

    [Fact]
    public async Task EditTextAsync_OriginalStillInClipboard_DoesNotComeBack()
    {
        ClipHistory history = await OpenHistoryWithAsync("original");

        await history.EditTextAsync(history.Clips[0], "edited");
        await history.TryAddAsync("original", Now);

        Assert.Equal(["edited"], history.Clips.Select(c => c.Text));
    }

    [Fact]
    public async Task EditTextAsync_EmptyTextOrDeletedClip_ChangesNothing()
    {
        ClipHistory history = await OpenHistoryWithAsync("a", "b");
        Clip deleted = history.Clips[0];
        await history.DeleteAsync(deleted);

        await history.EditTextAsync(deleted, "edited");
        await history.EditTextAsync(history.Clips[0], " ");

        Assert.Equal(["a"], history.Clips.Select(c => c.Text));
    }

    private async Task<ClipHistory> OpenHistoryWithAsync(params string[] texts)
    {
        ClipHistory history = _database.OpenHistory();
        foreach (string text in texts)
        {
            await history.TryAddAsync(text, Now);
        }

        return history;
    }
}
