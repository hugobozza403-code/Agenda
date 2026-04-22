using AgendaApi.Models;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace AgendaApi.DTOs
{
    /// <summary>
    /// Request DTO for creating/updating administrators with support for common frontend aliases.
    /// </summary>
    public class AdministratorUpsertRequest
    {
        [JsonPropertyName("id")]
        public string? Id { get; set; }

        [JsonPropertyName("userId")]
        public long? UserId { get; set; }

        [JsonPropertyName("projectId")]
        public long? ProjectId { get; set; }

        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("lastName")]
        public string? LastName { get; set; }

        [JsonPropertyName("email")]
        public string? Email { get; set; }

        [JsonPropertyName("telephone")]
        public string? Telephone { get; set; }

        [JsonPropertyName("user_id")]
        public long? UserIdSnake { set => UserId ??= value; }

        [JsonPropertyName("project_id")]
        public long? ProjectIdSnake { set => ProjectId ??= value; }

        [JsonPropertyName("lastname")]
        public string? LastNameLower { set => LastName ??= value; }

        [JsonPropertyName("last_name")]
        public string? LastNameSnake { set => LastName ??= value; }

        [JsonPropertyName("phone")]
        public string? Phone { set => Telephone ??= value; }

        [JsonPropertyName("telefone")]
        public string? Telefone { set => Telephone ??= value; }

        public List<string> Validate()
        {
            var errors = new List<string>();

            if (!UserId.HasValue || UserId.Value <= 0)
            {
                errors.Add("O campo 'userId' deve ser um número positivo.");
            }

            if (!ProjectId.HasValue || ProjectId.Value <= 0)
            {
                errors.Add("O campo 'projectId' deve ser um número positivo.");
            }

            if (string.IsNullOrWhiteSpace(Name) || Name.Trim().Length < 2)
            {
                errors.Add("O campo 'name' é obrigatório e deve ter ao menos 2 caracteres.");
            }

            if (string.IsNullOrWhiteSpace(LastName) || LastName.Trim().Length < 2)
            {
                errors.Add("O campo 'lastName' é obrigatório e deve ter ao menos 2 caracteres.");
            }

            if (string.IsNullOrWhiteSpace(Email))
            {
                errors.Add("O campo 'email' é obrigatório.");
            }
            else
            {
                var emailValidator = new EmailAddressAttribute();
                if (!emailValidator.IsValid(Email))
                {
                    errors.Add("O campo 'email' é inválido.");
                }
            }

            if (string.IsNullOrWhiteSpace(Telephone))
            {
                errors.Add("O campo 'telephone' é obrigatório.");
            }
            else
            {
                var digits = new string(Telephone.Where(char.IsDigit).ToArray());
                if (digits.Length < 10 || digits.Length > 15)
                {
                    errors.Add("O campo 'telephone' deve conter entre 10 e 15 dígitos.");
                }
            }

            return errors;
        }

        public Administrator ToAdministrator(Administrator? existing = null)
        {
            var administrator = existing ?? new Administrator();

            administrator.Id = string.IsNullOrWhiteSpace(Id) ? administrator.Id : Id;
            administrator.UserId = UserId ?? administrator.UserId;
            administrator.ProjectId = ProjectId ?? administrator.ProjectId;
            administrator.Name = Name?.Trim() ?? administrator.Name;
            administrator.LastName = LastName?.Trim() ?? administrator.LastName;
            administrator.Email = Email?.Trim() ?? administrator.Email;
            administrator.Telephone = NormalizePhone(Telephone) ?? administrator.Telephone;

            return administrator;
        }

        private static string? NormalizePhone(string? phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
            {
                return phone;
            }

            var trimmed = phone.Trim();
            var digits = new string(trimmed.Where(char.IsDigit).ToArray());
            return trimmed.StartsWith('+') ? $"+{digits}" : digits;
        }
    }
}
