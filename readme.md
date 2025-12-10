# API Empresas e Funcionários (.NET 8) 🏢

Este projeto é uma **API REST** desenvolvida em **.NET 8**, utilizando **Entity Framework Core** para ORM e **MySQL** como banco de dados, orquestrado via **Docker**.

O objetivo é permitir o gerenciamento de **Empresas** e seus **Funcionários**, com suporte completo às operações **CRUD** (Create, Read, Update, Delete) e documentação automática através do **Swagger**.

---

## 2. Como Executar o Projeto ▶️

### 2.1 Pré-requisitos

Certifique-se de ter os seguintes softwares instalados:

- [.NET SDK 8](https://dotnet.microsoft.com/download)
- [Docker Desktop](https://www.docker.com/products/docker-desktop)

---

## 3. Criando Container para o Banco de Dados 🐋

O projeto utiliza **MySQL** rodando em um container Docker.

> 📌 **O arquivo `docker-compose.yml` já está incluído na pasta do projeto. Você NÃO precisa criar nada.**

Para iniciar o serviço do banco de dados, execute o seguinte comando na pasta raiz do projeto:

```bash
docker compose up -d
```

---

## 4. Importando o Banco de Dados (Arquivo .SQL) 💾

O projeto já possui um arquivo de backup do banco de dados para ser importado:

```bash
empresasdb.sql
```

### 4.1 Copiando o arquivo para dentro do container

Execute o seguinte comando no terminal:

```bash
docker cp empresasdb.sql mysql_container_empresas:/empresasdb.sql
```

### 4.2 Acessando o MySQL dentro do container

Acesse o cliente MySQL no container:

```bash
docker exec -it mysql_container_empresas mysql -u root -p
```

Ao ser solicitada, digite a senha:

```bash
root123
```

### 4.3 Importando o banco de dados

Dentro do cliente MySQL, execute os comandos abaixo na ordem:

# Selecione o banco de dados:

```SQL
use empresasdb;
```

# Importe os dados a partir do arquivo SQL:

```SQL
SOURCE /empresasdb.sql;
```

**Se aparecerem várias mensagens "Query OK", a importação foi realizada com sucesso.**

# Valide a importação (Opcional):

As seguintes tabelas devem aparecer:

```SQL
SHOW TABLES;
```

**A tabela Empresas, Funcionarios e \_\_EFMigrationsHistory devem aparecer**

# Saia do cliente MySQL:

```SQL
\q
```

---

### 5. Rodando a Aplicação 🚀

Com o banco de dados pronto e o cliente MySQL fechado, execute o projeto com:

```bash
dotnet run
```

---

### 6. Acessando o Swagger (Documentação da API) 📄

Após a aplicação iniciar (o terminal indicará o status Now listening on...), abra o navegador e acesse a documentação interativa da API:

```bash
http://localhost:5167/swagger/
```
