namespace Creatoraven.Infrastructure.Execution.Invocation;

public interface IInvocationContextAccessor
{
    InvocationContext Current { get; }
}

public sealed class InvocationContextAccessor : IInvocationContextAccessor
{
    private InvocationContext? _current;

    public InvocationContext Current =>
        _current ?? throw new InvalidOperationException(
            "InvocationContext has not been initialized.");

    internal void Initialize(InvocationContext context)
    {
        if (_current is not null)
        {
            throw new InvalidOperationException(
                "InvocationContext has already been initialized.");
        }

        _current = context;
    }
}
