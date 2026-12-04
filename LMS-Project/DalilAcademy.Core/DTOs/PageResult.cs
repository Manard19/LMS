using System;
using System.Collections.Generic;
using System.Text;

namespace DalilAcademy.Core.DTOs
{
    public record PageResult<T>(List<T> Items, int TotalCount , int page , int PageSize)

    {
        public int totalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
    }
}
