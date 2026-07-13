using BusinessEntities;
using Common;
using Data.Indexes;
using Raven.Abstractions.Data;
using Raven.Client;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Data.Repositories
{
    [AutoRegister]
    public class UserRepository : Repository<User>, IUserRepository
    {
        private readonly IDocumentSession _documentSession;

        public UserRepository(IDocumentSession documentSession) : base(documentSession)
        {
            _documentSession = documentSession;
        }

        public IEnumerable<User> Get(UserTypes? userType = null, string name = null, string email = null)
        {
            var query = _documentSession.Advanced.DocumentQuery<User, UsersListIndex>();

            var hasFirstParameter = false;
            if (userType != null)
            {
                query = query.WhereEquals("Type", (int)userType);
                hasFirstParameter = true;
            }

            if (name != null)
            {
                if (hasFirstParameter)
                {
                    query = query.AndAlso();
                }
                else
                {
                    hasFirstParameter = true;
                }
                query = query.Where($"Name:*{name}*");
            }

            if (email != null)
            {
                if (hasFirstParameter)
                {
                    query = query.AndAlso();
                }
                query = query.WhereEquals("Email", email);
            }
            return query.ToList();
        }

        public IEnumerable<User> GetUsersByTagRaw(string tag)
        {
            if (string.IsNullOrWhiteSpace(tag))
            {
                return new List<User>();
            }

            // 1. Query the raw database collection directly (Bypasses all deleted indexes)
            var query = _documentSession.Advanced.DocumentQuery<User>();

            // 2. Fetch absolutely all users into memory using a safe paging loop
            var allUsers = new List<User>();
            int start = 0;
            int pageSize = 1024;

            while (true)
            {
                var pageResults = query.Skip(start).Take(pageSize).ToList();
                if (pageResults == null || pageResults.Count == 0)
                {
                    break;
                }

                allUsers.AddRange(pageResults);

                if (pageResults.Count < pageSize)
                {
                    break;
                }

                start += pageSize;
            }

            // 3. Filter the full dataset in C# memory to guarantee case-insensitivity
            string lowerTag = tag.ToLower().Trim();

            return allUsers
                .Where(u => u.Tags != null && u.Tags.Any(t => string.Equals(t.Trim(), lowerTag, StringComparison.OrdinalIgnoreCase)))
                .ToList();
        }

        public void DeleteAll()
        {
            base.DeleteAll<UsersListIndex>();
        }
    }
}