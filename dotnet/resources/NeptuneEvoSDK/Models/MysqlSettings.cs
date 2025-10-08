using System.Collections.Generic;

namespace Calamity.SDK.Models
{
    public class MysqlSettings : Mysql
    {
        public List<Mysql> OtherList = new List<Mysql>();
    }
}