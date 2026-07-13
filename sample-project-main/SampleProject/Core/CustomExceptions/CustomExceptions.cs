using System;
using System.Diagnostics;

namespace Core.CustomExceptions
{

    public class CustomExceptions : Exception
    {
        public Guid UserId { get; }

        public void UserAlreadyExistsException(Guid userId)
            
        {
            throw new ArgumentNullException($"User with id {userId} already exists.");
            
        }
    }
}
