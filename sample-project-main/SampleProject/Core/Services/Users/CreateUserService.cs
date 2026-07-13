using System;
using System.Collections.Generic;
using BusinessEntities;
using Common;
using Core.Factories;
using Data.Repositories;
using Raven.Abstractions.Data;
using Core.CustomExceptions;

namespace Core.Services.Users
{
    [AutoRegister]
    public class CreateUserService : ICreateUserService
    {
        private readonly IUpdateUserService _updateUserService;
        private readonly IIdObjectFactory<User> _userFactory;
        private readonly IUserRepository _userRepository;

        public CreateUserService(IIdObjectFactory<User> userFactory, IUserRepository userRepository, IUpdateUserService updateUserService)
        {
            _userFactory = userFactory;
            _userRepository = userRepository;
            _updateUserService = updateUserService;
        }

        public User Create(Guid id, string name, string email, UserTypes type, decimal? annualSalary, IEnumerable<string> tags)
        {
            // check if provided id already exists
            var userExists = _userRepository.Get(id);

            if (userExists != null)
            {
                throw new ArgumentOutOfRangeException(nameof(id), "User with the supplied Id already exists.");
            }

            if (!annualSalary.HasValue || annualSalary is null)
            {
                throw new ArgumentNullException(nameof(annualSalary), "Annual salary is required.");
            }

            var user = _userFactory.Create(id);
            _updateUserService.Update(user, name, email, type, annualSalary, tags);
            _userRepository.Save(user);
            return user;
        }
    }
}