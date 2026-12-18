namespace Archiver.Commands
{
    using Archiver.InputParser.DataObjects;

    public interface ICommand
    {
        Result Execute(ParsedArguments parsedArguments);
    }
}