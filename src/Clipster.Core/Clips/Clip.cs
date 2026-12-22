namespace Clipster.Core.Clips;

public sealed record Clip
{
    public int Id { get; set; }

    public required string Text { get; init; }

    public DateTimeOffset CopiedAt { get; init; }

    public bool IsPinned { get; init; }
}
