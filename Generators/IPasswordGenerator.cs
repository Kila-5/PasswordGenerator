using System;

namespace PasswordGenerator.Generators
{
    public interface IPasswordGenerator
    {
        string Generate(int length, bool useLower, bool useUpper, bool useDigits, bool useSpecial);
        string GetName();
    }
}