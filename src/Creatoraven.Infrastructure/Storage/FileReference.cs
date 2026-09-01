namespace Creatoraven.Infrastructure.Storage;

public sealed record FileReference
{
    public FileReference(string bucket, string objectKey)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(bucket);
        ArgumentException.ThrowIfNullOrWhiteSpace(objectKey);

        Bucket = bucket;
        ObjectKey = objectKey;
    }

    public string Bucket { get; }

    public string ObjectKey { get; }
}
