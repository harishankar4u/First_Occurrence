using System.Collections.Generic;

public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine(First_Occurrence("jsadbutsad", "sad"));
        Console.WriteLine(First_Occurrence("butsad", "sad"));
        Console.WriteLine(First_Occurrence("sadbutsad", "sad1"));
    }
    public static int First_Occurrence(string haystack, string needle)
    {
        int h = haystack.Length;
        int n = needle.Length;
        if (n == 0) return 0;
        if(n>h) return -1;
        for (int i = 0; i <= h-n; i++)
        {
            int j = 0;
            while(j<n && haystack[i+j]== needle[j])
            {
                j++;
            }
            if(j==n) return i;
            //if(haystack.Substring(i,n)== needle)
            //{
            //    return i;
            //}
        }
        return -1;
    }
}
