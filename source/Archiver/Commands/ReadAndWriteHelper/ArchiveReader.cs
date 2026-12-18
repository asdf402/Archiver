namespace Archiver.Commands.ReadAndWriteHelper
{
    using System.Text;
    using Archiver.Commands.DataObjects;

    public class ArchiveReader
    {
        public FileInformation ReadFileInformation(BinaryReader reader)
        {
            long fileSizeCompressed = reader.ReadInt64();
            long fileSizeUncompressed = reader.ReadInt64();
            int fileNameLength = reader.ReadInt32();

            byte[] fileNameByte = reader.ReadBytes(fileNameLength);
            string fileName = Encoding.UTF8.GetString(fileNameByte);

            return new FileInformation(
                fileName,
                fileSizeUncompressed,
                fileSizeCompressed);
        }

        public FileInformation ReadFileInformationWithoutUncompressed(BinaryReader reader)
        {
            long fileSizeCompressed = reader.ReadInt64();
            reader.BaseStream.Position += FileInformationTypeSize.FileSizeUncompressedTypeSize;
            int fileNameLength = reader.ReadInt32();

            byte[] fileNameByte = reader.ReadBytes(fileNameLength);
            string fileName = Encoding.UTF8.GetString(fileNameByte);

            return new FileInformation(
                fileName,
                0,
                fileSizeCompressed);
        }

        public MetaInformation ReadAllMetaInformation(BinaryReader reader)
        {
            return new MetaInformation(
                new DateTime(this.ReadCreationDateTicks(reader)),
                this.ReadCompressType(reader),
                this.ReadFileAmount(reader),
                this.ReadFileSizeUncompressed(reader));
        }

        public string ReadArchiveHeader(BinaryReader reader)
        {
            long oldPosition = reader.BaseStream.Position;

            reader.BaseStream.Position = ArchiveInformation.ArchiveHeaderPosition;

            byte[] archiveHeaderBytes = reader.ReadBytes(ArchiveInformation.ArchiveIdentifierLength);
            string archiveHeader = Encoding.UTF8.GetString(archiveHeaderBytes);

            reader.BaseStream.Position = oldPosition;

            return archiveHeader;
        }

        public uint ReadCompressType(BinaryReader reader)
        {
            long oldPosition = reader.BaseStream.Position;

            reader.BaseStream.Position = MetaInformationPositions.CompressTypeFilePosition;
            uint compressType = reader.ReadUInt32();

            reader.BaseStream.Position = oldPosition;

            return compressType;
        }

        public long ReadCreationDateTicks(BinaryReader reader)
        {
            long oldPosition = reader.BaseStream.Position;

            reader.BaseStream.Position = MetaInformationPositions.CreationDateFilePosition;
            long creationDateTicks = reader.ReadInt64();

            reader.BaseStream.Position = oldPosition;

            return creationDateTicks;
        }

        public uint ReadFileAmount(BinaryReader reader)
        {
            long oldPosition = reader.BaseStream.Position;

            reader.BaseStream.Position = MetaInformationPositions.FileAmountFilePosition;
            uint fileAmount = reader.ReadUInt32();

            reader.BaseStream.Position = oldPosition;

            return fileAmount;
        }

        public long ReadFileSizeUncompressed(BinaryReader reader)
        {
            long oldPosition = reader.BaseStream.Position;

            reader.BaseStream.Position = MetaInformationPositions.FilesSizeUncompressedFilePosition;
            long fileSizeUncompressed = reader.ReadInt64();

            reader.BaseStream.Position = oldPosition;

            return fileSizeUncompressed;
        }
    }
}