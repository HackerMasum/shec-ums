namespace UniCore.Domain.Students;

public sealed class StudentPhoto
{
    public const int MaxSizeBytes = 2 * 1024 * 1024;

    public Guid StudentId { get; private set; }

    public byte[] ImageData { get; private set; } = [];

    public string ContentType { get; private set; } = string.Empty;

    public int SizeBytes { get; private set; }

    public DateTimeOffset UpdatedAtUtc { get; private set; }

    private StudentPhoto()
    {
    }

    public static StudentPhoto Create(
        Guid studentId,
        byte[] imageData,
        string contentType)
    {
        if (studentId == Guid.Empty)
            throw new ArgumentException("Invalid student ID.");

        var photo = new StudentPhoto
        {
            StudentId = studentId
        };

        photo.Replace(imageData, contentType);

        return photo;
    }

    public void Replace(
        byte[] imageData,
        string contentType)
    {
        ArgumentNullException.ThrowIfNull(imageData);

        if (imageData.Length == 0 ||
            imageData.Length > MaxSizeBytes)
        {
            throw new ArgumentException(
                "Photograph must be between 1 byte and 2 MB.");
        }

        bool isJpeg =
            imageData.Length >= 4 &&
            imageData[0] == 0xFF &&
            imageData[1] == 0xD8 &&
            imageData[2] == 0xFF &&
            imageData[^2] == 0xFF &&
            imageData[^1] == 0xD9;

        bool isPng =
            imageData.Length >= 24 &&
            imageData.AsSpan(0, 8).SequenceEqual(
                new byte[]
                {
                    137, 80, 78, 71, 13, 10, 26, 10
                });

        if (!((contentType == "image/jpeg" && isJpeg) ||
              (contentType == "image/png" && isPng)))
        {
            throw new ArgumentException(
                "Only JPEG and PNG photographs are accepted.");
        }

        ImageData = imageData.ToArray();
        ContentType = contentType;
        SizeBytes = imageData.Length;
        UpdatedAtUtc = DateTimeOffset.UtcNow;
    }
}
