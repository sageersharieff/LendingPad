using System;

// ============================================================================
// Namespace: Core.Exceptions
//
// Contains custom exceptions used in the application, which are not standard
// .NET exceptions.
// ============================================================================
namespace Core.Exceptions
{
    /// <summary>
    /// The exception that is thrown when an attempt is made to create
    /// a user whose unique identifier already exists in the system.
    /// </summary>
    public class UserAlreadyExistsException : BusinessException
    {
        public Guid UserId { get; }

        public UserAlreadyExistsException(Guid userId) 
            : base($"User with id {userId} already exists.")
        {
            UserId = userId; 
        }
    }
}
