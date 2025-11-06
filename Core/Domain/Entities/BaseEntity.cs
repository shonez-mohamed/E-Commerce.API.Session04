using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class BaseEntity<TKey> // Genaric class [BaseClass] Specify the pk [PrimaryKey] type
    {
        public TKey Id { get; set; }  // Id : Guid , Id : string , Id : int
    }
}
