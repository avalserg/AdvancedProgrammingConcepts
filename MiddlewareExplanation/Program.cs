var pipe = new PipeBuilder(First)
    .AddPipe(typeof(Try))
    .AddPipe(typeof(Wrap))
    .Build();
pipe("Hello");
pipe("Hello 2");
void First(string msg)
{
    Console.WriteLine($"executing {msg} {nameof(First)} function");
}
void Second(string msg)
{
    Console.WriteLine($"executing {msg} {nameof(Second)} function");
}
//4
internal class PipeBuilder
{
    private Action<string> _mainAction;
    private List<Type> _pipeTypes;
    public PipeBuilder(Action<string> mainAction)
    {
        _mainAction = mainAction;
        _pipeTypes = new List<Type>();
    }

    public PipeBuilder AddPipe(Type pipeType)
    {
        if (!typeof(Pipe).IsAssignableFrom(pipeType))
        {
            throw new Exception();
        }
        _pipeTypes.Add(pipeType);
        return this;// for fluent chain
    }

    private Action<string> CreatePipe(int index)
    {
        Action<string> next =
            index < _pipeTypes.Count - 1
                ? CreatePipe(index + 1)
                : _mainAction;

        var instance = Activator.CreateInstance(_pipeTypes[index], next);

        if (instance is not Pipe pipe)
            throw new InvalidOperationException(
                $"Type {_pipeTypes[index].Name} must inherit Pipe");

        return pipe.Handle;
    }

    public Action<string> Build()
    {
        return CreatePipe(0);
    }
}

//1
internal abstract class Pipe
{
    protected Action<string> _action;
    public Pipe(Action<string> action)
    {
        _action = action;
    }

    public abstract void Handle(string msg);
}

//2
internal class Wrap : Pipe
{
    public Wrap(Action<string> action) : base(action)
    {
    }

    public override void Handle(string msg)
    {
        Console.WriteLine($"start executing {nameof(Wrap)} function");
        _action(msg);
        Console.WriteLine($"stop executing {nameof(Wrap)} function \n");
    }
}

//3
internal class Try : Pipe
{
    public Try(Action<string> action) : base(action)
    {
    }

    public override void Handle(string msg)
    {
        try
        {
            Console.WriteLine($"start executing {nameof(Try)} function");
            _action(msg);
        }
        catch (Exception)
        {

        }
    }
}