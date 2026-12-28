using System;
using System.Collections.Generic;


    namespace Navaja.Domain;

    public class Vinculo
    {
        public Guid Id { get; private set; } = Guid.NewGuid();

        public Guid ClienteId { get; private set; }
        public Cliente Cliente { get; private set; } = null!;

        public Guid BarbeariaId { get; private set; }
        public Barbearia Barbearia { get; private set; } = null!;

        public DateTime DataVinculo { get; private set; }

        public bool Ativo { get; private set; } = true;

        public List<HistoricoVinculo> Historicos { get; private set; } = [];

        private Vinculo() { }

        public Vinculo(Cliente cliente, Barbearia barbearia)
        {
            ArgumentNullException.ThrowIfNull(cliente);
            ArgumentNullException.ThrowIfNull(barbearia);

            if (!cliente.Ativo)
                throw new InvalidOperationException(
                    "Não é possível vincular um cliente inativo.");

            Cliente = cliente;
            ClienteId = cliente.Id;

            Barbearia = barbearia;
            BarbeariaId = barbearia.Id;

            DataVinculo = DateTime.UtcNow;
        }

        public void Inativar(string motivo)
        {
            if (!Ativo)
                throw new InvalidOperationException(
                    "O vínculo já está inativo.");

            if (string.IsNullOrWhiteSpace(motivo))
                throw new ArgumentException(
                    "O motivo da inativação é obrigatório.");

            Historicos.Add(
            HistoricoVinculo.CriarInativacao(this, motivo));

            Ativo = false;
        }

        public void Reativar()
        {
            if (Ativo)
                throw new InvalidOperationException(
                    "O vínculo já está ativo.");

            Historicos.Add(
            HistoricoVinculo.CriarReativacao(this));

            Ativo = true;
        }
    }
        

