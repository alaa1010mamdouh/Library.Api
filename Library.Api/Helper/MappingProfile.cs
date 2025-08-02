using AutoMapper;
using Library.Api.Dto;
using Library.Core.Entities;
using Library.Core.Entities.Dto;

namespace Library.Api.Helper
{
    public class MappingProfile:Profile 
    {
        public MappingProfile()
        {
            CreateMap<Reservation, ReservationDto>();

            CreateMap<Books, BookDto>()
             .ForMember(dest => dest.PublisherName, opt => opt.MapFrom(src => src.Publisher.Name))
             .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name))
             .ForMember(dest => dest.AuthorNames, opt => opt.MapFrom(src =>
                 src.BookAuthors.Select(ba => ba.Author.Name).ToList()));
            CreateMap<Publisher, PublisherDto>();
            CreateMap<Publisher, PublisherWithBooksDto>();
            // Detailed Book Mapping
            CreateMap<Books, BookDetailsDto>()
                .IncludeBase<Books, BookDto>()
                .ForMember(dest => dest.Authors, opt => opt.MapFrom(src =>
                    src.BookAuthors.Select(ba => new AuthorDto
                    {
                        Id = ba.Author.Id,
                        Name = ba.Author.Name,
                        Biography = ba.Author.Biography
                    }).ToList()));

            // Create Book Mapping
            CreateMap<CreateBookDto, Books>()
                .ForMember(dest => dest.BookAuthors, opt => opt.Ignore())
                .AfterMap((src, dest) => {
                    foreach (var authorId in src.AuthorIds)
                    {
                        dest.BookAuthors.Add(new BookAuthor { AuthorId = authorId });
                    }
                });

            // Update Book Mapping
           
            // Detailed Author → AuthorDetailsDto mapping
            CreateMap<Author, AuthorDetailsDto>()
                .IncludeBase<Author, AuthorDto>()
                .ForMember(dest => dest.Books,
                           opt => opt.MapFrom(src => src.BookAuthors.Select(ba => ba.Book)));

            // CreateAuthorDto → Author mapping
            CreateMap<CreateAuthorDto, Author>()
                .ForMember(dest => dest.BookAuthors, opt => opt.Ignore())
                .ForMember(dest => dest.Id, opt => opt.Ignore());

            // UpdateAuthorDto → Author mapping
            CreateMap<UpdateAuthorDto, Author>()
                .ForMember(dest => dest.BookAuthors, opt => opt.Ignore())
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) =>
                    srcMember != null && !srcMember.Equals(GetDefaultValue(srcMember.GetType()))));


            CreateMap<LibraryBranch,LibraryBranchDto>().ReverseMap();
            CreateMap<StaffMember, StaffMemberDetailDto>();
            CreateMap<Borrowing, BorrowingDto>();
            CreateMap<Borrowing, BorrowingDetailsDto>();
            CreateMap<CreateBorrowingDto, Borrowing>();
           
            CreateMap<Author, AuthorDto>().ReverseMap();
            CreateMap<User, UserDto>().ReverseMap();
        }
        private static object GetDefaultValue(Type type)
        {
            return type.IsValueType ? Activator.CreateInstance(type) : null;
        }


    }
}
