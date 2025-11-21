// NetID: txh512
// Name: Braeden Watkins
// Program: QuoteChain (basic blockchain implementation)

using System;
using System.Numerics;
using System.Security.Cryptography;
using System.Text;

class Program
{
    static void Main()
    {
        // set up SHA256 instance and random number generator
        SHA256 sha256 = SHA256.Create();
        byte[] nonceBytes = new byte[128];
        var rng = RandomNumberGenerator.Create();
        // genesis block
        string prevBlock = "9f0961de6d5c421b3a21fb30503929cf839dc4c0ae51ff6db600e69da6a140b3";
        byte[] prevBlockBytes = Convert.FromHexString(prevBlock);

        // loop to continuously add blocks
        while(true)
        {
            // get quote from pass off server (command line input)
            Console.WriteLine("Enter your quote:");
            // allow the string to be null
            string? quote = Console.ReadLine();
            // avoid null reference warning
            if( quote == null)
            {
                quote = "";
            }
            // turn quote into bytes
            byte[] quoteBytes = Encoding.ASCII.GetBytes(quote);
            // set bool for valid nonce search
            bool validNonce = false;

            // define nonce and blockHash
            BigInteger nonce = 0;
            byte[] blockHash = new byte[32];
            // check if the first 24 bits of blockHash are zero, if not, generate a new nonce and rehash
            while( !validNonce ){
                // get bytes from random number generator
                rng.GetBytes(nonceBytes);
                // compute the current block hash
                blockHash = sha256.ComputeHash(prevBlockBytes.Concat(nonceBytes).Concat(quoteBytes).ToArray());
                // check if first 3 bytes are zero
                validNonce = true;
                for( int i = 0; i < 3; i++ ){
                    // if not zero, set validNonce to false and break
                    if( blockHash[i] != 0 ){
                        validNonce = false;
                        break;
                    }
                }
            }
            // output nonce as integer for pass off server
            nonce = new BigInteger(nonceBytes, isUnsigned: true, isBigEndian: true);
            Console.WriteLine("nonce: " + nonce);
            // output block hash as hex string for pass off server
            string blockHashHex = Convert.ToHexString(blockHash);
            Console.WriteLine("blockHashHex: " + blockHashHex);
            // set previous block hash to current block hash for next iteration
            prevBlockBytes = blockHash;
        }
    }
}