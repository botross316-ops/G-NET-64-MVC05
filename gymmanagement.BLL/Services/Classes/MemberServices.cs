using gymmanagement.BLL.Services.interfaces;
using gymmanagement.BLL.ViewModel.MemberViewModel;
using gymmanagement.BLL.ViowModel.MemberViowModel;
using gymmanagement.DAL.Date.Models;
using gymmanagement.DAL.Repository.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace gymmanagement.BLL.Services.Classes
{
    public class MemberServices : IMemberServices
    {
        private readonly IGenericRepository<Membership> membershipRepository;
        private readonly IGenericRepository<plan> planRepository;
        public MemberServices(IGenericRepository<Member> MemberRepository, IGenericRepository<Membership> MembershipRepository, IGenericRepository<plan> planRepository) 
        {
            this.MemberRepository = MemberRepository;
            this. membershipRepository = MembershipRepository;
            this.planRepository = planRepository;
        }

        public IGenericRepository<Member> MemberRepository { get; }

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel member, CancellationToken ct = default)
        {
            // check Email
            var emailExist = await MemberRepository.AnyAsyvc(m => m.Email == member.Email, ct);

            var PhonelExist = await MemberRepository.AnyAsyvc(m => m.Phone == member.Phone, ct);

            if (emailExist && PhonelExist) return false;

            var MemberEntity = new Member()
            {
                Name = member.Name,
                Email = member.Email,
                Gender = member.Gender,
                Phone = member.Phone,
                DateofBirth = member.DateOfBirth.Value,
                Adress =new Adress()
                {
                    BuildingNumber=member.BuildingNumber,
                    City=member.City,
                    Street=member.Street,

                },
                healthRecord=new HealthRecord()
                {

                 Height=member.HealthRecordViewModel.Height .Value,
                 Weight=member.HealthRecordViewModel.Weight .Value,
                 BloodType = member.HealthRecordViewModel.BloodType,
                 Note=member.HealthRecordViewModel.Note,

                }
            };

            var result = await MemberRepository.AddAsync(MemberEntity);
            return result > 0;
        }
        

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var Member = await MemberRepository.GetAllyAsync(ct:ct);

            if (!Member.Any()) return [];
            //List<MemberViowModel> memberViowModel = new List<MemberViowModel>(); 

            //foreach (var item in Member)
            //{

            //    var MemberViowModel = new MemberViowModel()
            //    {
            //        Id = Item.Id,
            //        Name = Item.Name,
            //        Email = Item.Email,
            //        Gender = Item.Gender.ToString(),
            //        Phone = Item.Phone,
            //        Photo = Item.Photo,

            //    };
            //    memberViowModel.Add(MemberViowModel);


            //}
            //return memberViowModel;

            var MemberViewModel = Member.Select(item => new MemberViewModel()
            {

                Id = item.Id,
                Name = item.Name,
                Email = item.Email,
                Gender = item.Gender.ToString(),
                Phone = item.Phone,
                Photo = item.Photo,

            });
            return MemberViewModel;


        }

        public async Task<MemberViewModel?> GetMemberByIdAsync(int id, CancellationToken ct = default)
        {
            var Member= await MemberRepository.GetByIdAsync(id,ct);

            if (Member is null) return null;

            var Model = new MemberViewModel()
            {
                Name = Member.Name,
                Email = Member.Email,
                Gender = Member.Gender.ToString(),
                
                Photo = Member.Photo,
                Address = $"{Member.Adress?.BuildingNumber}{Member.Adress?.Street}{Member.Adress?.City }",

            };
            //var Membership= await membershipRepository.GetAllyAsync();
            var ActiveMembership= await membershipRepository.FirstOrDefaultAsync(m=>m.MemberId==Member.Id&& m.EndDate>DateTime.Now);

            if (ActiveMembership is  not null)
            {

                var activePlan = await planRepository.GetByIdAsync(ActiveMembership.PlanId, ct);
                Model.PlanName=activePlan?.Name;
                Model.MemberShipStartDate = ActiveMembership.CreateAt.ToString();
                Model.MemberShipEndDate = ActiveMembership.EndDate.ToString();


            }
            return Model;

        }
    }
}
