using System;
using System.Collections.Generic;
using System.Linq;
using Common.Extensions;

namespace BusinessEntities
{
    public class Order : IdObject
    {
        private readonly List<OrderItem> _items = new List<OrderItem>();
        private Guid _userId;
        private DateTime _createdDate = DateTime.UtcNow;

        public Guid UserId
        {
            get => _userId;
            private set => _userId = value;
        }

        public DateTime CreatedDate
        {
            get => _createdDate;
            private set => _createdDate = value;
        }

        public IEnumerable<OrderItem> Items
        {
            get => _items;
            private set => _items.Initialize(value);
        }

        public void SetUserId(Guid userId)
        {
            if (userId == Guid.Empty)
            {
                throw new ArgumentException("UserId was not provided.", nameof(userId));
            }
            _userId = userId;
        }

        public void SetItems(IEnumerable<OrderItem> items)
        {
            var itemsList = items?.ToList() ?? new List<OrderItem>();
            if (itemsList.Count == 0)
            {
                throw new ArgumentException("Order must contain at least one product.", nameof(items));
            }
            _items.Initialize(itemsList);
        }
    }
}
