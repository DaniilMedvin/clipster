using System.Collections.ObjectModel;

using Clipster.Core.Clips;

namespace Clipster.App.ViewModels;

public partial class MainWindowViewModel(ClipHistory history) : ViewModelBase
{
    public ReadOnlyObservableCollection<Clip> Clips { get; } = history.Clips;
}
