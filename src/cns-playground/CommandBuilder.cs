using System.CommandLine;

namespace cns_playground;

public class CommandBuilder
{
    private readonly Command _command;
    private readonly List<Option> _options = new();

    public CommandBuilder(string name)
    {
        _command = new Command(name);
    }

    public CommandBuilder AddOption<T>(Option<T> option)
    {
        _options.Add(option);
        _command.Add(option);
        return this;
    }

    public CommandBuilder SetAction(Action<ParseResult> action)
    {
        _command.SetAction(action);
        return this;
    }

    public Command Build()
    {
        return _command;
    }
}