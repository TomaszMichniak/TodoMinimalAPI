using AutoMapper;
using ToDoMinimalAPI.DTO;
using ToDoMinimalAPI.Models;

namespace ToDoMinimalAPI.Mappings
{
    public class TodoProfile :Profile
    {

        public TodoProfile()
        {
            CreateMap<TodoCreateDto, TodoItem>()
                .ForMember(dest => dest.PercentComplete, opt => opt.MapFrom(src => 0));
            CreateMap<TodoUpdateDto, TodoItem>()
                .ForMember(dest => dest.Id, opt => opt.Ignore());
        }
    }
}
