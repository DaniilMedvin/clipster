namespace Clipster.Core.Clips;

public sealed class Clip
{
    public int Id { get; set; }

    public required string Text { get; init; }

    public DateTimeOffset CopiedAt { get; init; }

    public bool IsPinned { get; set; }
}
