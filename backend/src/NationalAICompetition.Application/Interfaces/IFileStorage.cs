namespace NationalAICompetition.Application.Interfaces;

public interface IFileStorage
{
    Task<StoredFile> SaveAsync(Stream content, string originalFileName, string category, CancellationToken cancellationToken = default);
    Task<Stream> OpenReadAsync(string relativePath, CancellationToken cancellationToken = default);
}

public static class StorageCategories
{
    public const string SourceCode = "source";
    public const string Documents = "documents";
    public const string Videos = "videos";

    public static readonly string[] All = [SourceCode, Documents, Videos];
}

public sealed record StoredFile(string RelativePath, string Sha256, long SizeBytes);
