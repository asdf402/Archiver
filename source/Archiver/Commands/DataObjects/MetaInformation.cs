namespace Archiver.Commands.DataObjects
{
    using Archiver.Compressions;

    public class MetaInformation
    {
        public MetaInformation(DateTime creationDate, ICompression compression, uint fileAmount, long filesSizeUncompressed)
        {
            this.CreationDate = creationDate;
            this.Compress = compression;
            this.FileAmount = fileAmount;
            this.FilesSizeUncompressed = filesSizeUncompressed;
            this.SetCompressionType(compression);
        }

        public MetaInformation(DateTime creationDate, uint compressionType, uint fileAmount, long filesSizeUncompressed)
        {
            this.CreationDate = creationDate;
            this.CompressType = compressionType;
            this.FileAmount = fileAmount;
            this.FilesSizeUncompressed = filesSizeUncompressed;
            this.SetCompression(compressionType);
        }

        public DateTime CreationDate
        {
            get;
            private set;
        }

        public ICompression? Compress
        {
            get;
            private set;
        }

        public uint CompressType
        {
            get;
            private set;
        }

        public uint FileAmount
        {
            get;
            private set;
        }

        public long FilesSizeUncompressed
        {
            get;
            private set;
        }

        public void IncreaseFileAmount()
        {
            this.FileAmount++;
        }

        public void AddFileAmount(uint addedFileAmount)
        {
            this.FileAmount += addedFileAmount;
        }

        public void AddFileSizeUncompressed(long addedFileSizeUncompressed)
        {
            this.FilesSizeUncompressed += addedFileSizeUncompressed;
        }

        private void SetCompressionType(ICompression compression)
        {
            switch (compression)
            {
                case NoCompress:
                    this.CompressType = 0;
                    break;

                case RleCompress:
                    this.CompressType = 1;
                    break;

                default:
                    throw new ArgumentException("compression does not exist here");
            }
        }

        private void SetCompression(uint compressionType)
        {
            switch (compressionType)
            {
                case 0:
                    this.Compress = new NoCompress();
                    break;

                case 1:
                    this.Compress = new RleCompress();
                    break;

                default:
                    throw new ArgumentException("compression type does not exist here");
            }
        }
    }
}