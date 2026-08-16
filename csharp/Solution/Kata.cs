public class Kata
{
  public static string Remove(string s)
  {
    int index = s.LastIndexOf('!');

    if (index > -1)
    {
      return s.Remove(index, 1);
    }

    return s;
  }
}