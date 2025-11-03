using AutoMapper;
using Server.DTOs.Export;
using Server.Models;

namespace Server.Mapper
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Aluno, AlunoExportDto>()
                .ForMember(d => d.HistoricosEscolares, opt => opt.MapFrom(a => a.HistoricosEscolares))
                .ForMember(d => d.Questionarios, opt => opt.MapFrom(a => a.Questionarios));

            CreateMap<HistoricoEscolar, HistoricoExportDto>()
                .ForMember(d => d.Ano, opt => opt.MapFrom(s => s.Ano.Year))
                .ForMember(d => d.Itens, opt => opt.MapFrom(s => s.ItensHistorico));

            CreateMap<ItemHistorico, ItemHistoricoExportDto>()
                .ForMember(d => d.Disciplina, opt => opt.MapFrom(s => s.Disciplina.Nome))
                .ForMember(d => d.AreaConhecimento, opt => opt.MapFrom(s => s.Disciplina.AreaConhecimento));

            CreateMap<Questionario, QuestionarioExportDto>()
                .ForMember(d => d.Itens, opt => opt.MapFrom(q => q.ItemQuestionarios));

            CreateMap<ItemQuestionario, ItemQuestionarioExportDto>()
                .ForMember(d => d.Pergunta, opt => opt.MapFrom(i => i.Pergunta.Titulo))
                .ForMember(d => d.DataResposta, opt => opt.MapFrom(i => i.DataResposta));
        }
    }
}