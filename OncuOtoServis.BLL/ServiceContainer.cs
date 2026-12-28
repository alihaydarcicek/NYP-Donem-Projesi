using OncuOtoServis.BLL.Services;
using OncuOtoServis.DAL;
using OncuOtoServis.DAL.Repositories;
using OncuOtoServis.Entities.Interfaces;
using OncuOtoServis.Entities.Models;

namespace OncuOtoServis.BLL;

public sealed class ServiceContainer
{
    private readonly DbConnectionFactory _connectionFactory;

    public AracService AracService { get; }
    public UstaService UstaService { get; }
    public ParcaService ParcaService { get; }
    public ServisService ServisService { get; }

    public ServiceContainer(string? connectionString = null)
    {
        _connectionFactory = new DbConnectionFactory(connectionString);
        IAracRepository aracRepository = new AracRepository(_connectionFactory);
        IUstaRepository ustaRepository = new UstaRepository(_connectionFactory);
        IParcaRepository parcaRepository = new ParcaRepository(_connectionFactory);
        IServisKaydiRepository servisRepository = new ServisKaydiRepository(_connectionFactory);

        AracService = new AracService(aracRepository, servisRepository);
        UstaService = new UstaService(ustaRepository, servisRepository);
        ParcaService = new ParcaService(parcaRepository);
        ServisService = new ServisService(servisRepository, aracRepository, ustaRepository, parcaRepository);
    }

    public BaglantiSonucu VeritabaniBaglantisiniTestEt()
    {
        return _connectionFactory.BaglantiyiTestEt();
    }
}
