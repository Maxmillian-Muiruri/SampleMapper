
using AutoMapper;
using SampleMapper.DTOs;
using SampleMapper.Models;
namespace SampleMapper.Profiles
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {

            CreateMap<Employee, ResponceDTO>();

            // from db to client
            CreateMap<Employee, ResponceDTO>();
            // from client  to db
            CreateMap<RequestDTO, Employee>();
        }
    }
}
