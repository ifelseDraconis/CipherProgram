namespace CipherDarkedge
{
    public class CipherCore
    {
        public string Encrypt(string plainText)
        {
            // Simple Caesar cipher for demonstration purposes, this takes a string input of simple text and shifts each character by 4 positions.
            // Note: This is not secure and is only for illustrative purposes.
            // the point of this code is to have a simple encryption method.
            // In a real-world scenario, use a robust encryption library.
            // Example: 'A' becomes 'E', 'B' becomes 'F', etc.

            // first we break the string into a character array
            char[] buffer = plainText.ToCharArray();
            // we itterate through each character in the array, shifting it to the right by 4 positions
            for (int i = 0; i < buffer.Length; i++)
            {
                char letter = buffer[i];
                letter = (char)(letter + 3);
                // we then add the letters back to the buffer at the position after they are changed
                buffer[i] = letter;
            }
            // finally we return the modified character array as a new string
            return new string(buffer);
        }

        public string Decrypt(string cipherText)
        {
            // Simple Caesar cipher decryption for demonstration purposes, this takes a string input of cipher text and shifts each character back by 4 positions.
            // Note: This is not secure and is only for illustrative purposes.
            // the point of this code is to have a simple decryption method.
            // In a real-world scenario, use a robust encryption library.
            // Example: 'E' becomes 'A', 'F' becomes 'B', etc.
            // first we break the string into a character array
            char[] buffer = cipherText.ToCharArray();

            // we itterate through each character in the array, shifting it to the left by 4 positions
            for (int i = 0; i < buffer.Length; i++)
            {
                // if the character went beyond z when shifting, we now need to undo that.
                char letter = buffer[i];
                letter = (char)(letter - 3);
                // we then add the letters back to the buffer at the position after they are changed
                buffer[i] = letter;
            }
            // finally we return the modified character array as a new string
            return new string(buffer);
        }
    }
}
