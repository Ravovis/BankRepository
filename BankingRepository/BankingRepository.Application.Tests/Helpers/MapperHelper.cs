using AutoMapper;
using BankingRepository.Application.Mappings;
using Microsoft.Extensions.Logging;

namespace BankingRepository.Application.Tests.Helpers;

public static class MapperHelper
{
    public static IMapper CreateMapper()
    {
        var loggerFactory = LoggerFactory.Create(builder => { });

        return new MapperConfiguration(cfg => cfg.AddProfile(new MappingProfile()), loggerFactory).CreateMapper();

    }
}