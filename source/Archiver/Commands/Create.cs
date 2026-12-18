namespace Archiver.Commands
{
    using Archiver.Commands.DataObjects;
    using Archiver.Commands.ReadAndWriteHelper;
    using Archiver.ConsoleOutput;
    using Archiver.InputParser.DataObjects;

    public class Create : ICommand
    {
        public Result Execute(ParsedArguments parsedArguments)
        {
            MetaInformation metaInformation = this.CreateNewMetaInformation(parsedArguments);

            try
            {
                FileStream destination = new FileStream(parsedArguments.Destination, FileMode.CreateNew);
                using (BinaryWriter binaryWriter = new BinaryWriter(destination))
                {
                    new ArchiveWriter().WriteMetaInformation(binaryWriter, metaInformation);
                }
            }
            catch (IOException)
            {
                return new Result(true, ConsoleErrorOutput.WriteCouldNotOpenDestination, parsedArguments.Destination);
            }

            return new Append().AppendFiles(parsedArguments, metaInformation, MetaInformationPositions.EndOfMetaInformation);
        }

        private MetaInformation CreateNewMetaInformation(ParsedArguments parsedArguments)
        {
            return new MetaInformation(
                DateTime.UtcNow,
                parsedArguments.Compress,
                0,
                0);
        }
    }
}