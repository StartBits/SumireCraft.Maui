using System.Windows.Input;

namespace SumireCraft.Maui.Controls;

// Hears a command for whoever it was given to, and holds them weakly: a command lives in a view model,
// which can outlive the page by far, and most commands hold whoever listens to them strongly. The owner
// holds the listener, for those that hold their listeners weakly instead, as .NET MAUI's Command does.
// Once the owner is gone, the listener stays with the command until it next speaks.
internal sealed class CommandListener<T>
    where T : class
{
    private readonly WeakReference<T> _owner;

    private readonly ICommand _command;

    private readonly Action<T> _changed;

    // What is to be done must not hold the owner either: a static lambda.
    public CommandListener(T owner, ICommand command, Action<T> changed)
    {
        _owner = new WeakReference<T>(owner);
        _command = command;
        _changed = changed;
        _command.CanExecuteChanged += OnCanExecuteChanged;
    }

    public void Stop() => _command.CanExecuteChanged -= OnCanExecuteChanged;

    private void OnCanExecuteChanged(object? sender, EventArgs e)
    {
        if (_owner.TryGetTarget(out var owner))
        {
            _changed(owner);
        }
        else
        {
            Stop();
        }
    }
}
