// WARNING: Do not modify! Generated file.

namespace UnityEngine.Purchasing.Security {
    public class GooglePlayTangle
    {
        private static byte[] data = System.Convert.FromBase64String("A/MpNaRTavA1AFQgxy6O942XGaqnsRTk9YUDCNuBw0IiropEe8zdZN4saeiaKC5BbLp0BI45qbxaejh4Pg4HU25BkdntMn/au683rUcVCmVlrvHRdYNX0dQHGXTIGXqr1SFY+xq6uTDKDdEBWG+NlySYCYQPWVWmeuMoeqkRvDwfL+kuzHqk46d82YqZ9JgrODz+cja1fRuu+UGgAD4cP6J7cRcIDHhllUjhNixGO/xEvJVI3mzvzN7j6OfEaKZoGePv7+/r7u1s7+Hu3mzv5Oxs7+/udOWkbzbOEMGzco1jZg+GTHDa3nXoDrYlF+W7Dg6Hr8PW6E/cM87BF0I95bHWJ/evhBXPqrmzEncldVxfUuXWWb1O41al1AT+evfiQ+zt7+7v");
        private static int[] order = new int[] { 3,2,5,8,11,13,10,10,9,9,13,13,13,13,14 };
        private static int key = 238;

        public static readonly bool IsPopulated = true;

        public static byte[] Data() {
        	if (IsPopulated == false)
        		return null;
            return Obfuscator.DeObfuscate(data, order, key);
        }
    }
}
