namespace Lab3.ApplicationLayer.DTO.клиент
{
    using System;
    using Lab3;

    /// <summary>
    /// Базовое DTO для клиент.
    /// </summary>
    public class клиентDtoBase
    {
        /// <summary>
        /// Id.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Заполняет ДТО данными из переданного объекта.
        /// </summary>
        /// <param name="source">Объект с данными.</param>
        /// <returns>Полученное ДТО.</returns>
        public virtual клиентDtoBase FillFromClass(клиент source)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Заполняет переданный объект данными из ДТО.
        /// </summary>
        /// <param name="destination">Объект для обновления.</param>
        public virtual void UpdateFromDto(клиент destination)
        {
            throw new NotImplementedException();
        }
    }
}
