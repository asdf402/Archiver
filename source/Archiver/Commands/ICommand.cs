using Archiver.InputParser.DataObjects;

namespace Archiver.Commands
{
    public interface ICommand
    {
        Result Execute(ParsedArguments parsedArguments);
    }
}