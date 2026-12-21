using Clipster.Core.Clips;

namespace Clipster.Tests.Clips;

public class ClipHistoryTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 21, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public void TryAdd_NewText_AddsOnTop()
    {
        var history = new ClipHistory();
        history.TryAdd("first", Now);

        bool isAdded = history.TryAdd("second", Now.AddSeconds(1));

        Assert.True(isAdded);
        Assert.Equal(["second", "first"], history.Clips.Select(c => c.Text));
    }

    [Fact]
    public void TryAdd_SameTextTwiceInRow_SavesOnce()
    {
        var history = new ClipHistory();
        history.TryAdd("same", Now);

        bool isAdded = history.TryAdd("same", Now.AddSeconds(1));

        Assert.False(isAdded);
        Assert.Single(history.Clips);
    }

    [Fact]
    public void TryAdd_SameTextNotInRow_SavesAgain()
    {
        var history = new ClipHistory();
        history.TryAdd("a", Now);
        history.TryAdd("b", Now);

        bool isAdded = history.TryAdd("a", Now);

        Assert.True(isAdded);
        Assert.Equal(["a", "b", "a"], history.Clips.Select(c => c.Text));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   \n")]
    public void TryAdd_EmptyText_Skips(string? text)
    {
        var history = new ClipHistory();

        bool isAdded = history.TryAdd(text, Now);

        Assert.False(isAdded);
        Assert.Empty(history.Clips);
    }

    [Fact]
    public void TryAdd_NewText_KeepsCopiedAt()
    {
        var history = new ClipHistory();

        history.TryAdd("text", Now);

        Assert.Equal(Now, history.Clips[0].CopiedAt);
    }
}
