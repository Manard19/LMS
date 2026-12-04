using System;
using System.Collections.Generic;
using System.Text;

namespace DalilAcademy.Core.Storage
{
    public interface IImageService
    {
        Task <String> SaveCourseImgAsync(Stream Content, string FileName , long Length);
        void DeleteCourseImg(string ImgUrl);
    }
}
