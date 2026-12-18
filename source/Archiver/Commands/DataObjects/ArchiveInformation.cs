namespace Archiver.Commands.DataObjects
{
    using System.Text;

    public class ArchiveInformation
    {
        public const string ArchiveIdentifier = "ARCHIVE";

        public const int ArchiveHeaderPosition = 0;

        public static readonly int ArchiveIdentifierLength = Encoding.UTF8.GetByteCount(ArchiveIdentifier);

        public byte[] ArchiveIdentifierBytes
        {
            get
            {
                return Encoding.UTF8.GetBytes(ArchiveIdentifier);
            }
        }
    }
}