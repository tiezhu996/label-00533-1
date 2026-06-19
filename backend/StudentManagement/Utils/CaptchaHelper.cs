using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Png;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;
using SixLabors.ImageSharp.Drawing.Processing;
using System.Collections.Concurrent;

namespace StudentManagement.Utils;

public class CaptchaHelper
{
    private static readonly ConcurrentDictionary<string, CaptchaItem> _captchaStore = new();
    private static readonly Random _random = new();
    private const string Chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
    private const int CaptchaLength = 4;
    private const int ExpireMinutes = 5;

    // 简单的数字字模 (5x7 点阵)
    private static readonly Dictionary<char, int[]> CharPatterns = new()
    {
        ['A'] = new[] { 0,1,1,1,0, 1,0,0,0,1, 1,0,0,0,1, 1,1,1,1,1, 1,0,0,0,1, 1,0,0,0,1, 1,0,0,0,1 },
        ['B'] = new[] { 1,1,1,1,0, 1,0,0,0,1, 1,0,0,0,1, 1,1,1,1,0, 1,0,0,0,1, 1,0,0,0,1, 1,1,1,1,0 },
        ['C'] = new[] { 0,1,1,1,0, 1,0,0,0,1, 1,0,0,0,0, 1,0,0,0,0, 1,0,0,0,0, 1,0,0,0,1, 0,1,1,1,0 },
        ['D'] = new[] { 1,1,1,1,0, 1,0,0,0,1, 1,0,0,0,1, 1,0,0,0,1, 1,0,0,0,1, 1,0,0,0,1, 1,1,1,1,0 },
        ['E'] = new[] { 1,1,1,1,1, 1,0,0,0,0, 1,0,0,0,0, 1,1,1,1,0, 1,0,0,0,0, 1,0,0,0,0, 1,1,1,1,1 },
        ['F'] = new[] { 1,1,1,1,1, 1,0,0,0,0, 1,0,0,0,0, 1,1,1,1,0, 1,0,0,0,0, 1,0,0,0,0, 1,0,0,0,0 },
        ['G'] = new[] { 0,1,1,1,0, 1,0,0,0,1, 1,0,0,0,0, 1,0,1,1,1, 1,0,0,0,1, 1,0,0,0,1, 0,1,1,1,0 },
        ['H'] = new[] { 1,0,0,0,1, 1,0,0,0,1, 1,0,0,0,1, 1,1,1,1,1, 1,0,0,0,1, 1,0,0,0,1, 1,0,0,0,1 },
        ['J'] = new[] { 0,0,0,0,1, 0,0,0,0,1, 0,0,0,0,1, 0,0,0,0,1, 1,0,0,0,1, 1,0,0,0,1, 0,1,1,1,0 },
        ['K'] = new[] { 1,0,0,0,1, 1,0,0,1,0, 1,0,1,0,0, 1,1,0,0,0, 1,0,1,0,0, 1,0,0,1,0, 1,0,0,0,1 },
        ['L'] = new[] { 1,0,0,0,0, 1,0,0,0,0, 1,0,0,0,0, 1,0,0,0,0, 1,0,0,0,0, 1,0,0,0,0, 1,1,1,1,1 },
        ['M'] = new[] { 1,0,0,0,1, 1,1,0,1,1, 1,0,1,0,1, 1,0,0,0,1, 1,0,0,0,1, 1,0,0,0,1, 1,0,0,0,1 },
        ['N'] = new[] { 1,0,0,0,1, 1,1,0,0,1, 1,0,1,0,1, 1,0,0,1,1, 1,0,0,0,1, 1,0,0,0,1, 1,0,0,0,1 },
        ['P'] = new[] { 1,1,1,1,0, 1,0,0,0,1, 1,0,0,0,1, 1,1,1,1,0, 1,0,0,0,0, 1,0,0,0,0, 1,0,0,0,0 },
        ['Q'] = new[] { 0,1,1,1,0, 1,0,0,0,1, 1,0,0,0,1, 1,0,0,0,1, 1,0,1,0,1, 1,0,0,1,0, 0,1,1,0,1 },
        ['R'] = new[] { 1,1,1,1,0, 1,0,0,0,1, 1,0,0,0,1, 1,1,1,1,0, 1,0,1,0,0, 1,0,0,1,0, 1,0,0,0,1 },
        ['S'] = new[] { 0,1,1,1,0, 1,0,0,0,1, 1,0,0,0,0, 0,1,1,1,0, 0,0,0,0,1, 1,0,0,0,1, 0,1,1,1,0 },
        ['T'] = new[] { 1,1,1,1,1, 0,0,1,0,0, 0,0,1,0,0, 0,0,1,0,0, 0,0,1,0,0, 0,0,1,0,0, 0,0,1,0,0 },
        ['U'] = new[] { 1,0,0,0,1, 1,0,0,0,1, 1,0,0,0,1, 1,0,0,0,1, 1,0,0,0,1, 1,0,0,0,1, 0,1,1,1,0 },
        ['V'] = new[] { 1,0,0,0,1, 1,0,0,0,1, 1,0,0,0,1, 1,0,0,0,1, 0,1,0,1,0, 0,1,0,1,0, 0,0,1,0,0 },
        ['W'] = new[] { 1,0,0,0,1, 1,0,0,0,1, 1,0,0,0,1, 1,0,1,0,1, 1,0,1,0,1, 1,1,0,1,1, 1,0,0,0,1 },
        ['X'] = new[] { 1,0,0,0,1, 0,1,0,1,0, 0,0,1,0,0, 0,0,1,0,0, 0,0,1,0,0, 0,1,0,1,0, 1,0,0,0,1 },
        ['Y'] = new[] { 1,0,0,0,1, 0,1,0,1,0, 0,0,1,0,0, 0,0,1,0,0, 0,0,1,0,0, 0,0,1,0,0, 0,0,1,0,0 },
        ['Z'] = new[] { 1,1,1,1,1, 0,0,0,0,1, 0,0,0,1,0, 0,0,1,0,0, 0,1,0,0,0, 1,0,0,0,0, 1,1,1,1,1 },
        ['2'] = new[] { 0,1,1,1,0, 1,0,0,0,1, 0,0,0,0,1, 0,0,0,1,0, 0,0,1,0,0, 0,1,0,0,0, 1,1,1,1,1 },
        ['3'] = new[] { 0,1,1,1,0, 1,0,0,0,1, 0,0,0,0,1, 0,0,1,1,0, 0,0,0,0,1, 1,0,0,0,1, 0,1,1,1,0 },
        ['4'] = new[] { 0,0,0,1,0, 0,0,1,1,0, 0,1,0,1,0, 1,0,0,1,0, 1,1,1,1,1, 0,0,0,1,0, 0,0,0,1,0 },
        ['5'] = new[] { 1,1,1,1,1, 1,0,0,0,0, 1,1,1,1,0, 0,0,0,0,1, 0,0,0,0,1, 1,0,0,0,1, 0,1,1,1,0 },
        ['6'] = new[] { 0,1,1,1,0, 1,0,0,0,0, 1,0,0,0,0, 1,1,1,1,0, 1,0,0,0,1, 1,0,0,0,1, 0,1,1,1,0 },
        ['7'] = new[] { 1,1,1,1,1, 0,0,0,0,1, 0,0,0,1,0, 0,0,1,0,0, 0,0,1,0,0, 0,0,1,0,0, 0,0,1,0,0 },
        ['8'] = new[] { 0,1,1,1,0, 1,0,0,0,1, 1,0,0,0,1, 0,1,1,1,0, 1,0,0,0,1, 1,0,0,0,1, 0,1,1,1,0 },
        ['9'] = new[] { 0,1,1,1,0, 1,0,0,0,1, 1,0,0,0,1, 0,1,1,1,1, 0,0,0,0,1, 0,0,0,0,1, 0,1,1,1,0 },
    };

    public (string Key, string Code, string ImageBase64) GenerateCaptcha()
    {
        var code = GenerateCode();
        var key = Guid.NewGuid().ToString("N");
        var imageBase64 = GenerateImage(code);

        CleanExpiredCaptchas();

        _captchaStore[key] = new CaptchaItem
        {
            Code = code,
            ExpireTime = DateTime.Now.AddMinutes(ExpireMinutes)
        };

        return (key, code, imageBase64);
    }

    public bool ValidateCaptcha(string key, string code)
    {
        if (string.IsNullOrEmpty(key) || string.IsNullOrEmpty(code))
            return false;

        if (!_captchaStore.TryRemove(key, out var item))
            return false;

        if (item.ExpireTime < DateTime.Now)
            return false;

        return string.Equals(item.Code, code, StringComparison.OrdinalIgnoreCase);
    }

    private static string GenerateCode()
    {
        var code = new char[CaptchaLength];
        for (int i = 0; i < CaptchaLength; i++)
        {
            code[i] = Chars[_random.Next(Chars.Length)];
        }
        return new string(code);
    }

    private static string GenerateImage(string code)
    {
        const int width = 120;
        const int height = 40;
        const int charWidth = 5;
        const int charHeight = 7;
        const int scale = 3;

        using var image = new Image<Rgba32>(width, height);

        // 背景色
        image.Mutate(ctx => ctx.Fill(Color.White));

        // 添加干扰线
        for (int i = 0; i < 5; i++)
        {
            var color = Color.FromRgb(
                (byte)_random.Next(150, 220),
                (byte)_random.Next(150, 220),
                (byte)_random.Next(150, 220)
            );
            var points = new PointF[]
            {
                new(_random.Next(width), _random.Next(height)),
                new(_random.Next(width), _random.Next(height))
            };
            image.Mutate(ctx => ctx.DrawLine(color, 1, points));
        }

        // 添加噪点
        for (int i = 0; i < 80; i++)
        {
            var x = _random.Next(width);
            var y = _random.Next(height);
            var color = Color.FromRgb(
                (byte)_random.Next(100, 200),
                (byte)_random.Next(100, 200),
                (byte)_random.Next(100, 200)
            );
            image[x, y] = color;
        }

        // 绘制字符（使用点阵）
        int startX = 10;
        for (int i = 0; i < code.Length; i++)
        {
            var c = code[i];
            if (!CharPatterns.TryGetValue(c, out var pattern))
                continue;

            var color = Color.FromRgb(
                (byte)_random.Next(0, 100),
                (byte)_random.Next(0, 100),
                (byte)_random.Next(0, 100)
            );

            int offsetY = 5 + _random.Next(-2, 3);

            for (int row = 0; row < charHeight; row++)
            {
                for (int col = 0; col < charWidth; col++)
                {
                    if (pattern[row * charWidth + col] == 1)
                    {
                        // 放大绘制
                        for (int sy = 0; sy < scale; sy++)
                        {
                            for (int sx = 0; sx < scale; sx++)
                            {
                                int px = startX + col * scale + sx;
                                int py = offsetY + row * scale + sy;
                                if (px >= 0 && px < width && py >= 0 && py < height)
                                {
                                    image[px, py] = color;
                                }
                            }
                        }
                    }
                }
            }

            startX += charWidth * scale + 5 + _random.Next(-2, 3);
        }

        using var ms = new MemoryStream();
        image.Save(ms, new PngEncoder());
        return $"data:image/png;base64,{Convert.ToBase64String(ms.ToArray())}";
    }

    private static void CleanExpiredCaptchas()
    {
        var expiredKeys = _captchaStore
            .Where(x => x.Value.ExpireTime < DateTime.Now)
            .Select(x => x.Key)
            .ToList();

        foreach (var key in expiredKeys)
        {
            _captchaStore.TryRemove(key, out _);
        }
    }

    private class CaptchaItem
    {
        public string Code { get; set; } = string.Empty;
        public DateTime ExpireTime { get; set; }
    }
}
