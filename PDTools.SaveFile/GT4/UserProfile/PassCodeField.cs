using System;
using System.Text;

using Syroot.BinaryData.Memory;

namespace PDTools.SaveFile.GT4.UserProfile;

/// <summary>
/// The 32-byte passcode of a course or license record. The game fills all 32 bytes with digits and no terminator, while
/// WriteStringFix always ends the field with a zero, which replaced the last digit of every passcode at each save. The
/// bytes read are kept and written back unchanged unless the passcode text was changed.
/// </summary>
internal static class PassCodeField
{
    public const int Length = 32;

    public static byte[] Read(ref SpanReader sr)
    {
        byte[] raw = sr.ReadBytes(Length);
        return raw;
    }

    public static string Text(byte[] raw)
    {
        int end = Array.IndexOf(raw, (byte)0);
        return Encoding.ASCII.GetString(raw, 0, end < 0 ? raw.Length : end);
    }

    public static void Write(ref SpanWriter sw, string? text, byte[]? raw)
    {
        text ??= string.Empty;
        if (raw is not null && raw.Length == Length && Text(raw) == text)
        {
            sw.WriteBytes(raw);
            return;
        }
        byte[] field = new byte[Length];
        Encoding.ASCII.GetBytes(text, 0, Math.Min(text.Length, Length), field, 0);
        sw.WriteBytes(field);
    }
}
