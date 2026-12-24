using UniCore.App.Models.Students;

namespace UniCore.App.Services.Students;

public static class StudentPhotoPicker
{
    public const int MaxSizeBytes = 2 * 1024 * 1024;

    public static async Task<StudentPhotoRequest?> PickAsync(
        CancellationToken cancellationToken = default)
    {
#if WINDOWS
        var path = PickWindowsFile();
        if (path is null) return null;
        using var source = System.IO.File.OpenRead(path);
#else
        var file = await FilePicker.Default.PickAsync(
            new PickOptions
            {
                PickerTitle = "Select student photograph",
                FileTypes = FilePickerFileType.Images
            });

        if (file is null)
            return null;

        using var source = await file.OpenReadAsync();
#endif
        using var destination = new MemoryStream();

        var buffer = new byte[81920];

        while (true)
        {
            var count = await source.ReadAsync(
                buffer.AsMemory(),
                cancellationToken);

            if (count == 0)
                break;

            if (destination.Length + count > MaxSizeBytes)
                throw new InvalidOperationException(
                    "Photograph must not exceed 2 MB.");

            await destination.WriteAsync(
                buffer.AsMemory(0, count),
                cancellationToken);
        }

        var bytes = destination.ToArray();

        var isPng = bytes.Length >= 24 &&
            bytes.AsSpan(0, 8).SequenceEqual(
                new byte[] {137,80,78,71,13,10,26,10});

        var isJpeg = bytes.Length >= 4 &&
            bytes[0] == 255 &&
            bytes[1] == 216 &&
            bytes[2] == 255 &&
            bytes[^2] == 255 &&
            bytes[^1] == 217;

        if (!isPng && !isJpeg)
            throw new InvalidOperationException(
                "Select a valid JPEG or PNG photograph.");

        return new StudentPhotoRequest(
            bytes,
            isPng ? "image/png" : "image/jpeg");
    }

    public static ImageSource CreateImageSource(byte[] bytes)
        => ImageSource.FromStream(
            () => new MemoryStream(bytes, writable: false));

#if WINDOWS
    [System.Runtime.InteropServices.StructLayout(
        System.Runtime.InteropServices.LayoutKind.Sequential,
        CharSet = System.Runtime.InteropServices.CharSet.Unicode)]
    private struct OpenFileName
    {
        public int lStructSize;
        public IntPtr hwndOwner;
        public IntPtr hInstance;
        public string? lpstrFilter;
        public IntPtr lpstrCustomFilter;
        public int nMaxCustFilter;
        public int nFilterIndex;
        public IntPtr lpstrFile;
        public int nMaxFile;
        public IntPtr lpstrFileTitle;
        public int nMaxFileTitle;
        public string? lpstrInitialDir;
        public string? lpstrTitle;
        public int Flags;
        public short nFileOffset;
        public short nFileExtension;
        public string? lpstrDefExt;
        public IntPtr lCustData;
        public IntPtr lpfnHook;
        public IntPtr lpTemplateName;
        public IntPtr pvReserved;
        public int dwReserved;
        public int FlagsEx;
    }

    [System.Runtime.InteropServices.DllImport(
        "comdlg32.dll",
        CharSet = System.Runtime.InteropServices.CharSet.Unicode,
        ExactSpelling = true)]
    [return: System.Runtime.InteropServices.MarshalAs(
        System.Runtime.InteropServices.UnmanagedType.Bool)]
    private static extern bool GetOpenFileNameW(
        ref OpenFileName dialog);

    [System.Runtime.InteropServices.DllImport(
        "comdlg32.dll",
        ExactSpelling = true)]
    private static extern uint CommDlgExtendedError();

    private static string? PickWindowsFile()
    {
        var window = Microsoft.Maui.Controls.Application.Current?
            .Windows.FirstOrDefault()?.Handler?.PlatformView
            as Microsoft.UI.Xaml.Window;

        if (window is null)
            throw new InvalidOperationException(
                "Application window is unavailable.");

        const int capacity = 32768;

        var buffer = System.Runtime.InteropServices.Marshal
            .AllocHGlobal(capacity * sizeof(char));

        try
        {
            System.Runtime.InteropServices.Marshal.WriteInt16(
                buffer, 0);

            var dialog = new OpenFileName
            {
                lStructSize = System.Runtime.InteropServices.Marshal
                    .SizeOf<OpenFileName>(),

                hwndOwner = WinRT.Interop.WindowNative
                    .GetWindowHandle(window),

                lpstrFilter =
                    "Photographs (*.jpg;*.jpeg;*.png)\0" +
                    "*.jpg;*.jpeg;*.png\0" +
                    "JPEG photographs\0*.jpg;*.jpeg\0" +
                    "PNG photographs\0*.png\0\0",

                nFilterIndex = 1,
                lpstrFile = buffer,
                nMaxFile = capacity,
                lpstrTitle = "Select student photograph",
                lpstrInitialDir = Environment.GetFolderPath(
                    Environment.SpecialFolder.MyPictures),

                Flags = 0x00080000 |
                        0x00001000 |
                        0x00000800 |
                        0x00000008 |
                        0x00000004
            };

            if (!GetOpenFileNameW(ref dialog))
            {
                var error = CommDlgExtendedError();

                if (error == 0)
                    return null;

                throw new InvalidOperationException(
                    $"Windows file dialog failed: 0x{error:X8}");
            }

            return System.Runtime.InteropServices.Marshal
                .PtrToStringUni(buffer);
        }
        finally
        {
            System.Runtime.InteropServices.Marshal
                .FreeHGlobal(buffer);
        }
    }
#endif
}
