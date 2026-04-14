using System.ComponentModel;
using System.Security.Cryptography;
using System.Text;

namespace ExpressTrack.Extensions;

public static partial class StringExtensions
{
    /// <summary>
    /// 转换为MD5加密后的字符串（32位）
    /// </summary>
    public static string ToMD5String(this string str)
    {
        if (string.IsNullOrEmpty(str))
            return string.Empty;

        MD5 md5 = MD5.Create();
        byte[] inputBytes = Encoding.UTF8.GetBytes(str);
        byte[] hashBytes = md5.ComputeHash(inputBytes);

        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < hashBytes.Length; i++)
        {
            sb.Append(hashBytes[i].ToString("x2"));
        }
        md5.Dispose();

        return sb.ToString();
    }

    /// <summary>
    /// 转换为MD5加密后的字符串（16位）
    /// </summary>
    public static string ToMD5String16(this string str)
    {
        return str.ToMD5String().Substring(8, 16);
    }

    /// <summary>
    /// Base64加密
    /// </summary>
    public static string Base64Encode(this string source)
    {
        return Base64Encode(source, Encoding.UTF8);
    }

    /// <summary>
    /// Base64加密
    /// </summary>
    public static string Base64Encode(this string source, Encoding encoding)
    {
        if (string.IsNullOrEmpty(source))
            return source;

        try
        {
            byte[] bytes = encoding.GetBytes(source);
            return Convert.ToBase64String(bytes);
        }
        catch
        {
            return source;
        }
    }

    /// <summary>
    /// Base64解密
    /// </summary>
    public static string Base64Decode(this string result)
    {
        return Base64Decode(result, Encoding.UTF8);
    }

    /// <summary>
    /// Base64解密
    /// </summary>
    public static string Base64Decode(this string result, Encoding encoding)
    {
        if (string.IsNullOrEmpty(result))
            return result;

        try
        {
            byte[] bytes = Convert.FromBase64String(result);
            return encoding.GetString(bytes);
        }
        catch
        {
            return result;
        }
    }

    /// <summary>
    /// 判断字符串是否为空或空白
    /// </summary>
    public static bool IsNullOrEmpty(this string str)
    {
        return string.IsNullOrEmpty(str);
    }

    /// <summary>
    /// 判断字符串是否不为空
    /// </summary>
    public static bool IsNotEmpty(this string str)
    {
        return !string.IsNullOrEmpty(str);
    }
}

public static class EnumExtensions
{
    /// <summary>
    /// 获取枚举的Description特性值
    /// </summary>
    public static string GetDescription(this Enum value)
    {
        var type = value.GetType();
        var name = Enum.GetName(type, value);
        if (name == null)
            return string.Empty;

        var field = type.GetField(name);
        if (field == null)
            return string.Empty;

        var attr = Attribute.GetCustomAttribute(field, typeof(DescriptionAttribute)) as DescriptionAttribute;
        return attr?.Description ?? name;
    }
}
