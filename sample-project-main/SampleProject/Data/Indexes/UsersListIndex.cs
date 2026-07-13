using System.Linq;
using BusinessEntities;
using Raven.Abstractions.Indexing;
using Raven.Client.Indexes;

namespace Data.Indexes
{
    public class UsersListIndex : AbstractIndexCreationTask<User>
    {
        public UsersListIndex()
        {
            Map = users => from user in users
                           select new
                           {
                               Type = user.Type,
                               Name = user.Name,
                               Email = user.Email,
                               Tags = user.Tags
                           };

            Index(x => x.Type, FieldIndexing.NotAnalyzed);

        }
    }
}