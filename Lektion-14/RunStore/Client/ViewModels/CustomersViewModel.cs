using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Client.DTOs;
using CommunityToolkit.Mvvm.ComponentModel;
using Core.Entities;
using Core.Interfaces;
using Core.Specifications;

namespace Client.ViewModels;

public partial class CustomersViewModel : ViewModelBase
{
    private readonly IGenericRepository<Customer>? _repo;
    private readonly IMapper? _mapper;

    [ObservableProperty]
    public partial ObservableCollection<CustomersListDto> Customers { get; set; } = [];

    public CustomersViewModel()
    {
        PageTitle = "Kunder";
    }

    public CustomersViewModel(IGenericRepository<Customer> repo, IMapper mapper)
    {
        PageTitle = "Kunder";
        _mapper = mapper;
        _repo = repo;
        Init();
    }

    private async void Init()
    {
        await LoadCustomers();
    }
    private async Task LoadCustomers()
    {
        try
        {
            if (_repo is not null)
            {

                var entities = await _repo.ListAsync(new CustomerSpecification());
                var customers = _mapper!.Map<List<CustomersListDto>>(entities);
                // Projicering...
                // var customers = entities.Select(c => new CustomersListDto
                // {
                //     Id = c.Id,
                //     FirstName = c.FirstName,
                //     LastName = c.LastName,
                //     Email = c.Email,
                //     Phone = c.Phone ?? "Saknas",
                //     Address = c.Addresses.First().AddressLine,
                //     PostalCode = c.Addresses.First().PostalCode.Code,
                //     City = c.Addresses.First().PostalCode.City.Name
                // });

                Customers = new ObservableCollection<CustomersListDto>(customers);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}
