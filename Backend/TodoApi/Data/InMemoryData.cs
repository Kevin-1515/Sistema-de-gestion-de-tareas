using System.Collections.Generic;
using TodoApi.Models;

namespace TodoApi.Data
{
    public static class InMemoryData
    {
        public static List<User> Users { get; set; } = new();
 
    }
}