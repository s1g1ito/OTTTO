using UnityEngine;

public class CodeGenerator
{
    public static string GeneratedCode;

    public static void Generate()
    {
        // –ˆ‰ñV‚µ‚¢4Œ…‚ÌˆÃØ”Ô†‚ğ¶¬
        GeneratedCode = Random.Range(1000, 10000).ToString();

        Debug.Log("¡‰ñ‚ÌˆÃØ”Ô†: " + GeneratedCode);
    }
}