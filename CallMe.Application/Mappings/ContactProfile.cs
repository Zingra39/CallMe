using AutoMapper;
using CallMe.Application.Common;
using CallMe.Application.Contacts.Commands.CreateContact;
using CallMe.Application.Contacts.Dtos;
using CallMe.Domain.Entities;

namespace CallMe.Application.Mappings;

public class ContactProfile : Profile
{
    public ContactProfile()
    {
        CreateMap<CreateContactCommand, Contact>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.Cpf, o => o.MapFrom(s => Normalization.OnlyNumbers(s.Cpf)))
            // E-mails e telefones são adicionados pelo domínio (Contact.AddEmail/AddPhone)
            .ForMember(d => d.Emails, o => o.Ignore())
            .ForMember(d => d.Phones, o => o.Ignore());

        CreateMap<AddressDto, Address>()
            .ForMember(d => d.ZipCode, o => o.MapFrom(s => s.ZipCode == null ? null : Normalization.OnlyNumbers(s.ZipCode)));

        CreateMap<EmailDto, Email>()
            .ForMember(d => d.Address, o => o.MapFrom(s => Normalization.Email(s.Address)));

        CreateMap<PhoneDto, Phone>()
            .ForMember(d => d.Number, o => o.MapFrom(s => Normalization.OnlyNumbers(s.Number)));
    }
}
