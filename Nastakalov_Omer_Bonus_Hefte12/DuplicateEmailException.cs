using System;
namespace StudentImporter
{
    public class DuplicateEmailException : Exception
    {
        public DuplicateEmailException(string email)
            : base("E-poçt artıq var: " + email) { }
    }
}
