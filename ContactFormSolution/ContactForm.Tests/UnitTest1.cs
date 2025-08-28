using ContactFormApi.Model;
using ContactFormApi.Services;

namespace ContactForm.Tests
{
    public class ContactFormServiceTests
    {
        private readonly ContactFormService _service;

        public ContactFormServiceTests()
        {
            _service = new ContactFormService();
        }

        [Fact]
        public void Create_ShouldAddNewForm()
        {
            var form = new BaseContactForm
            {
                Name = "Test",
                Phone = "123456",
                Email = "test@test.com",
                Departments = new List<string> { "Support" },
                Message = "Help needed"
            };

            var result = _service.Create(form);

            Assert.NotNull(result);
            Assert.Equal("Test", result.Name);
            Assert.Equal("123456", result.Phone);
        }

        [Fact]
        public void Get_ShouldReturnForm_WhenExists()
        {
            var form = new BaseContactForm
            {
                Name = "GetMe",
                Phone = "111",
                Email = "get@test.com",
                Departments = new List<string> { "IT" },
                Message = "Get test"
            };

            var created = _service.Create(form);
            var fetched = _service.Get(created.Id);

            Assert.NotNull(fetched);
            Assert.Equal("GetMe", fetched.Name);
        }

        [Fact]
        public void GetAll_ShouldReturnList()
        {
            var form = new BaseContactForm
            {
                Name = "AllTest",
                Phone = "222",
                Email = "all@test.com",
                Departments = new List<string> { "HR" },
                Message = "All test"
            };

            _service.Create(form);

            var all = _service.GetAll();

            Assert.NotEmpty(all);
            Assert.Contains(all, f => f.Name == "AllTest");
        }

        [Fact]
        public void Update_ShouldModifyExistingForm()
        {
            var form = new BaseContactForm
            {
                Name = "Before Update",
                Phone = "333",
                Email = "before@test.com",
                Departments = new List<string> { "Sales" },
                Message = "Before"
            };

            var created = _service.Create(form);

            created.Name = "After Update";
            created.Phone = "444";
            created.Email = "after@test.com";
            created.Departments = new List<string> { "HR" };
            created.Message = "After";

            _service.Update(created.Id, created);

            var updated = _service.Get(created.Id);

            Assert.NotNull(updated);
            Assert.Equal("After Update", updated.Name);
            Assert.Equal("444", updated.Phone);
        }

        [Fact]
        public void Delete_ShouldRemoveForm()
        {
            var form = new BaseContactForm
            {
                Name = "DeleteMe",
                Phone = "555",
                Email = "delete@test.com",
                Departments = new List<string> { "Support" },
                Message = "Delete test"
            };

            var created = _service.Create(form);

            _service.Delete(created.Id);

            var deleted = _service.Get(created.Id);
            Assert.Null(deleted);
        }
    }
}
