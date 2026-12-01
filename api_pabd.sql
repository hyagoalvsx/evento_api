CREATE DATABASE gestao_processos_db;
USE gestao_processos_db;

CREATE TABLE usuarios (
    id INT NOT NULL AUTO_INCREMENT,
    nome VARCHAR(200) NOT NULL,
    email VARCHAR(320) NOT NULL,
    senha_hash VARCHAR(512) NOT NULL,
    PRIMARY KEY (id),
    UNIQUE KEY uq_usuarios_email (email)
);

CREATE TABLE `clientes` (
   `id` int NOT NULL AUTO_INCREMENT,
   `nome` varchar(200) NOT NULL,
   PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
 
CREATE TABLE `processos` (
   `id_pro` int NOT NULL AUTO_INCREMENT,
   `id_cli_pro` int DEFAULT NULL,
   `numero_pro` varchar(200) NOT NULL,
   `data_pro` date NOT NULL,
   `interessado_pro` varchar(200) NOT NULL,
   `assunto_pro` varchar(300) NOT NULL,
   `descricao_pro` text,
   `situacao_pro` varchar(50) NOT NULL DEFAULT 'Aberto',
   `created_at` timestamp NOT NULL DEFAULT CURRENT_TIMESTAMP,
   PRIMARY KEY (`id_pro`),
   KEY `id_cli_pro_idx` (`id_cli_pro`),
   CONSTRAINT `fk_cli_pro` FOREIGN KEY (`id_cli_pro`) REFERENCES `clientes` (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

create table marcacoes (
	id_mar int primary key not null auto_increment,
	nome_mar varchar (255) not null
);

create table processos_marcacoes (
	marcacao_id int  not null,
    processo_id int not null,
    primary key(marcacao_id, processo_id),
    constraint fk_processos_marcacoes_marcacoes foreign key (marcacao_id) references marcacoes (id_mar) on delete cascade,
    constraint fk_processos_marcacoes_processos foreign key (processo_id) references processos (id_pro) on delete cascade
);

INSERT INTO clientes (nome) VALUES
('hyago alves'),
('João da Silva'),
('Maria Oliveira'),
('Empresa ABC Ltda.'),
('Carlos Souza'),
('Prefeitura Municipal de Exemplo'),
('Ana Paula Santos'),
('José Ferreira'),
('Construtora XYZ Ltda.'),
('Mariana Costa'),
('Instituto Brasileiro de Exemplo');

INSERT INTO processos 
    (id_cli_pro, numero_pro, data_pro, interessado_pro, assunto_pro, descricao_pro, situacao_pro) 
VALUES
    (1, '2026/000001', '2026-01-10', 'João da Silva', 'Solicitação de documentação', 'Processo referente à solicitação de documentação administrativa.', 'Aberto'),
    (2, '2026/000002', '2026-01-15', 'Maria Oliveira', 'Pedido de revisão cadastral', 'Solicitação de revisão e atualização dos dados cadastrais.', 'Em análise'),
    (3, '2026/000003', '2026-01-20', 'Empresa ABC Ltda.', 'Licenciamento de atividade', 'Processo para análise de documentação e licenciamento de atividade.', 'Aberto'),
    (4, '2026/000004', '2026-02-05', 'Carlos Souza', 'Requerimento administrativo', 'Requerimento protocolado para análise do setor responsável.', 'Concluído'),
    (5, '2026/000005', '2026-02-12', 'Prefeitura Municipal de Exemplo', 'Convênio institucional', 'Processo relacionado à formalização de convênio institucional.', 'Em análise'),
    (6, '2026/000006', '2026-02-18', 'Ana Paula Santos', 'Solicitação de benefício', 'Pedido de concessão de benefício conforme documentação apresentada.', 'Aberto'),
    (7, '2026/000007', '2026-03-01', 'José Ferreira', 'Regularização documental', 'Processo de regularização de documentação pendente.', 'Pendente'),
    (8, '2026/000008', '2026-03-08', 'Construtora XYZ Ltda.', 'Aprovação de projeto', 'Análise de projeto apresentado para aprovação.', 'Em análise'),
    (9, '2026/000009', '2026-03-15', 'Mariana Costa', 'Recurso administrativo', 'Recurso apresentado contra decisão administrativa anterior.', 'Em recurso'),
    (10, '2026/000010', '2026-03-22', 'Instituto Brasileiro de Exemplo', 'Parceria institucional', 'Solicitação de formalização de parceria entre as instituições.', 'Aberto'),
    (1, '2026/000011', '2026-04-02', 'João da Silva', 'Atualização de cadastro', 'Solicitação de atualização das informações cadastrais.', 'Concluído'),
    (3, '2026/000012', '2026-04-10', 'Empresa ABC Ltda.', 'Renovação de licença', 'Processo de renovação de licença administrativa.', 'Em análise'),
    (5, '2026/000013', '2026-04-18', 'Prefeitura Municipal de Exemplo', 'Prestação de contas', 'Análise de documentos referentes à prestação de contas.', 'Pendente'),
    (8, '2026/000014', '2026-05-03', 'Construtora XYZ Ltda.', 'Regularização de obra', 'Processo referente à regularização de obra existente.', 'Aberto'),
    (10, '2026/000015', '2026-05-12', 'Instituto Brasileiro de Exemplo', 'Solicitação de informações', 'Solicitação de informações para instrução de processo administrativo.', 'Concluído');

INSERT INTO usuarios (nome, email, senha_hash) VALUES
('Hyago Alves de Oliveira Rodrigues', 'hyago.alves@exemplo.com', '$2y$10$1q2w3e4r5t6y7u8i9o0p1q2w3e4r5t6y7u8i9o0p1q2w3e4r5t6y7'),
('João da Silva', 'joao.silva@exemplo.com', '$2y$10$9m8n7b6v5c4x3z2a1s0d9m8n7b6v5c4x3z2a1s0d9m8n7b6v5c4x3'),
('Maria Oliveira', 'maria.oliveira@exemplo.com', '$2y$10$a1s2d3f4g5h6j7k8l9z0x1c2v3b4n5m6q7w8e9r0t1y2u3i4o5p6a'),
('Carlos Souza', 'carlos.souza@exemplo.com', '$2y$10$p0o9i8u7y6t5r4e3w2q1p0o9i8u7y6t5r4e3w2q1p0o9i8u7y6t5r');
INSERT INTO usuarios (nome, email, senha_hash) 
VALUES ('Afonsinha meuamor', 'afonsinha.amore@exemplo.com', '1234567890');

select * from usuarios;
SELECT * FROM clientes;
SELECT * FROM processos;
select * from marcacoes;
select * from processos_marcacoes;