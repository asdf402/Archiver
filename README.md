# Archiver

A C#/.NET command-line application for creating, extending and extracting archives in a custom binary `.dat` format, with optional Run-Length Encoding (RLE) compression. Archives store file contents, relative file paths, the archive creation date, compression mode and file sizes.

## Prerequisites and Setup

- .NET 10 SDK
- PowerShell (for the example commands; the application also works from other terminals)
- A terminal opened in the directory containing `Archiver.csproj`
- An existing input directory containing the files to archive

For a quick test, create a sample input directory and a non-empty text file containing repetitive data. Run these PowerShell commands from the project directory using a new input directory to avoid overwriting existing test data:

```powershell
New-Item -ItemType Directory -Path ./input
Set-Content -Path ./input/test.txt -Value ('A' * 100) -NoNewline -Encoding ascii
```

The sample commands below assume `input` is next to `Archiver.csproj`. The output directories do not need to be created manually; extraction creates them as needed. Use lowercase `.dat` filenames and store archives outside the input directory. The examples assume the filename serialization issue described under Known Limitations has been corrected.

## Commands

| Command | Description | Required arguments |
| --- | --- | --- |
| `-c`, `--create` | Create a new archive. | `-s`, `-d` |
| `-a`, `--append` | Add files to an existing archive using its compression mode. | `-s`, `-d` |
| `-x`, `--extract` | Extract files from an existing archive. | `-s`, `-d` |
| `-i`, `--info` | Display archive metadata and individual file sizes. | `-s` |
| `-l`, `--list` | List archived file paths. | `-s` |

### Options

| Option | Description |
| --- | --- |
| `-s`, `--source` | Input directory for create/append; archive file for extract/info/list. |
| `-d`, `--destination` | Archive file for create/append; output directory for extract. |
| `-rle`, `--rleCompress` | Enable RLE compression when creating an archive. |
| `-r`, `--retry` | Maximum number of attempts (1–10, default: 1). |
| `-w`, `--wait` | Delay between attempts in seconds (1–10, default: 1). |

Specify the main command first. Run `dotnet run` without arguments to display the command overview. Missing or invalid arguments result in an error and exit code 1.

## Usage Examples

### Without compression

```powershell
dotnet run -- -c -s ./input -d ./test.dat
dotnet run -- -i -s ./test.dat
dotnet run -- -l -s ./test.dat
dotnet run -- -x -s ./test.dat -d ./output
```

The archive is created without compression, and the original file should be restored as `output/test.txt`.

### With RLE compression

```powershell
dotnet run -- -c -s ./input -d ./compressed.dat -rle
dotnet run -- -i -s ./compressed.dat
dotnet run -- -l -s ./compressed.dat
dotnet run -- -x -s ./compressed.dat -d ./output-rle
```

RLE stores runs of identical bytes as count/value pairs (up to 255 bytes per run). The sample file's 100 identical bytes are encoded in two bytes, excluding archive metadata. Files with little repetition may become larger instead.

The compression mode is stored in the archive and automatically selected during extraction.

To verify both results, compare their SHA-256 hashes with the original:

```powershell
Get-FileHash ./input/test.txt, ./output/test.txt, ./output-rle/test.txt
```

### Append files

Create another input directory and add a new file to the existing archive:

```powershell
New-Item -ItemType Directory -Path ./input-more
Set-Content -Path ./input-more/second.txt -Value 'Another file'
dotnet run -- -a -s ./input-more -d ./test.dat
dotnet run -- -l -s ./test.dat
```

## Existing Files and Directories

- **Create:** An existing archive is never overwritten. Running the same create command again fails with an error. Choose another filename or intentionally remove the old archive before recreating it. The parent directory of the archive must already exist.
- **Append:** The destination archive must exist. Duplicate relative file paths can be added; the application does not deduplicate or replace entries.
- **Extract:** Missing output directories and required subdirectories are created as needed. Existing directories are reused and existing files are silently skipped, not overwritten. If an archive contains duplicate paths, the first extracted file is retained.
- Empty input directories are not stored as separate entries; extracting an empty archive may not create the destination directory.

## Known Limitations

- Only files in the input directory and its immediate subdirectories are discovered. Empty files are not supported by the current RLE encoder.
- Retries apply to thrown exceptions, not every reported I/O error. Failed creation can leave a partial archive behind.
- Sorry for the nearly non existent error handling.
- Only extract trusted archives; stored paths are not checked to ensure they remain inside the output directory.
