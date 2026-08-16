public class Kata
{
  public static string Remove(string s)
  {
    char c = s[s.Length - 1];

    return c == '!' ? s.Substring(0, s.Length - 1) : s;
  }
}