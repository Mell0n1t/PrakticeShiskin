--
-- PostgreSQL database dump
--

\restrict 5ehPDhhFyDJhvzbxkjMO4ENNl5qPXpnZxaQf1rMLQEKtrBKXSoEASQ5mTFwpNJx

-- Dumped from database version 18.6
-- Dumped by pg_dump version 18.6

-- Started on 2026-12-23 12:36:45

SET statement_timeout = 0;
SET lock_timeout = 0;
SET idle_in_transaction_session_timeout = 0;
SET transaction_timeout = 0;
SET client_encoding = 'UTF8';
SET standard_conforming_strings = on;
SELECT pg_catalog.set_config('search_path', '', false);
SET check_function_bodies = false;
SET xmloption = content;
SET client_min_messages = warning;
SET row_security = off;

SET default_tablespace = '';

SET default_table_access_method = heap;

--
-- TOC entry 226 (class 1259 OID 17987)
-- Name: logs; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.logs (
    id integer NOT NULL,
    userid integer,
    username character varying(50),
    "time" timestamp without time zone DEFAULT now(),
    level character varying(10),
    action character varying(50),
    details text
);


ALTER TABLE public.logs OWNER TO postgres;

--
-- TOC entry 225 (class 1259 OID 17986)
-- Name: logs_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.logs_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.logs_id_seq OWNER TO postgres;

--
-- TOC entry 5056 (class 0 OID 0)
-- Dependencies: 225
-- Name: logs_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.logs_id_seq OWNED BY public.logs.id;


--
-- TOC entry 224 (class 1259 OID 17960)
-- Name: operations; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.operations (
    id integer NOT NULL,
    productid integer NOT NULL,
    userid integer NOT NULL,
    type character varying(10) NOT NULL,
    quantity integer NOT NULL,
    date timestamp without time zone DEFAULT now(),
    comment text,
    CONSTRAINT operations_quantity_check CHECK ((quantity > 0)),
    CONSTRAINT operations_type_check CHECK (((type)::text = ANY ((ARRAY['IN'::character varying, 'OUT'::character varying])::text[])))
);


ALTER TABLE public.operations OWNER TO postgres;

--
-- TOC entry 223 (class 1259 OID 17959)
-- Name: operations_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.operations_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.operations_id_seq OWNER TO postgres;

--
-- TOC entry 5057 (class 0 OID 0)
-- Dependencies: 223
-- Name: operations_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.operations_id_seq OWNED BY public.operations.id;


--
-- TOC entry 222 (class 1259 OID 17945)
-- Name: products; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.products (
    id integer NOT NULL,
    name character varying(200) NOT NULL,
    category character varying(100),
    price numeric(12,2) NOT NULL,
    quantity integer NOT NULL,
    supplier character varying(200),
    contacts character varying(200),
    CONSTRAINT products_price_check CHECK ((price > (0)::numeric)),
    CONSTRAINT products_quantity_check CHECK ((quantity >= 0))
);


ALTER TABLE public.products OWNER TO postgres;

--
-- TOC entry 221 (class 1259 OID 17944)
-- Name: products_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.products_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.products_id_seq OWNER TO postgres;

--
-- TOC entry 5058 (class 0 OID 0)
-- Dependencies: 221
-- Name: products_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.products_id_seq OWNED BY public.products.id;


--
-- TOC entry 220 (class 1259 OID 17930)
-- Name: users; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.users (
    id integer NOT NULL,
    username character varying(50) NOT NULL,
    passwordhash character varying(64) NOT NULL,
    role character varying(20) NOT NULL,
    createdat timestamp without time zone DEFAULT now(),
    CONSTRAINT users_role_check CHECK (((role)::text = ANY ((ARRAY['Admin'::character varying, 'Storekeeper'::character varying])::text[])))
);


ALTER TABLE public.users OWNER TO postgres;

--
-- TOC entry 219 (class 1259 OID 17929)
-- Name: users_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.users_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.users_id_seq OWNER TO postgres;

--
-- TOC entry 5059 (class 0 OID 0)
-- Dependencies: 219
-- Name: users_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.users_id_seq OWNED BY public.users.id;


--
-- TOC entry 4876 (class 2604 OID 17990)
-- Name: logs id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.logs ALTER COLUMN id SET DEFAULT nextval('public.logs_id_seq'::regclass);


--
-- TOC entry 4874 (class 2604 OID 17963)
-- Name: operations id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.operations ALTER COLUMN id SET DEFAULT nextval('public.operations_id_seq'::regclass);


--
-- TOC entry 4873 (class 2604 OID 17948)
-- Name: products id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.products ALTER COLUMN id SET DEFAULT nextval('public.products_id_seq'::regclass);


--
-- TOC entry 4871 (class 2604 OID 17933)
-- Name: users id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.users ALTER COLUMN id SET DEFAULT nextval('public.users_id_seq'::regclass);


--
-- TOC entry 5050 (class 0 OID 17987)
-- Dependencies: 226
-- Data for Name: logs; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public.logs VALUES (1, 1, 'admin', '2026-12-23 10:42:36.36161', 'INFO', 'LOGIN', 'Роль: Admin');
INSERT INTO public.logs VALUES (2, 2, 'sklad1', '2026-12-23 10:42:36.36161', 'INFO', 'LOGIN', 'Роль: Storekeeper');
INSERT INTO public.logs VALUES (3, 1, 'admin', '2026-12-23 10:47:45.307024', 'INFO', 'LOGIN', 'Роль: Admin');
INSERT INTO public.logs VALUES (4, 1, 'admin', '2026-12-23 10:48:06.904271', 'INFO', 'IN', 'Гвозди 100мм: +500');


--
-- TOC entry 5048 (class 0 OID 17960)
-- Dependencies: 224
-- Data for Name: operations; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public.operations VALUES (1, 1, 2, 'IN', 100, '2026-12-23 10:42:36.36161', 'Первичное поступление');
INSERT INTO public.operations VALUES (2, 2, 2, 'IN', 50, '2026-12-23 10:42:36.36161', 'Поставка от Стройторг');
INSERT INTO public.operations VALUES (3, 3, 1, 'OUT', 10, '2026-12-23 10:42:36.36161', 'Списание по заказу');
INSERT INTO public.operations VALUES (4, 1, 1, 'IN', 500, '2026-12-23 10:48:06.89526', '');


--
-- TOC entry 5046 (class 0 OID 17945)
-- Dependencies: 222
-- Data for Name: products; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public.products VALUES (2, 'Цемент М500', 'Строймат.', 450.00, 120, 'АО Стройторг', '+7 900 222-22-22');
INSERT INTO public.products VALUES (3, 'Краска белая', 'Отделка', 890.00, 45, 'ООО Колор', '+7 900 333-33-33');
INSERT INTO public.products VALUES (1, 'Гвозди 100мм', 'Крепёж', 120.00, 1000, 'ООО Метиз', '+7 900 111-11-11');


--
-- TOC entry 5044 (class 0 OID 17930)
-- Dependencies: 220
-- Data for Name: users; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public.users VALUES (1, 'admin', '240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9', 'Admin', '2026-12-23 10:42:36.36161');
INSERT INTO public.users VALUES (2, 'sklad1', '5994471abb01112afcc18159f6cc74b4f511b99806da59b3caf5a9c173cacfc5', 'Storekeeper', '2026-12-23 10:42:36.36161');


--
-- TOC entry 5060 (class 0 OID 0)
-- Dependencies: 225
-- Name: logs_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.logs_id_seq', 4, true);


--
-- TOC entry 5061 (class 0 OID 0)
-- Dependencies: 223
-- Name: operations_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.operations_id_seq', 4, true);


--
-- TOC entry 5062 (class 0 OID 0)
-- Dependencies: 221
-- Name: products_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.products_id_seq', 3, true);


--
-- TOC entry 5063 (class 0 OID 0)
-- Dependencies: 219
-- Name: users_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.users_id_seq', 2, true);


--
-- TOC entry 4892 (class 2606 OID 17996)
-- Name: logs logs_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.logs
    ADD CONSTRAINT logs_pkey PRIMARY KEY (id);


--
-- TOC entry 4890 (class 2606 OID 17975)
-- Name: operations operations_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.operations
    ADD CONSTRAINT operations_pkey PRIMARY KEY (id);


--
-- TOC entry 4888 (class 2606 OID 17958)
-- Name: products products_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.products
    ADD CONSTRAINT products_pkey PRIMARY KEY (id);


--
-- TOC entry 4884 (class 2606 OID 17941)
-- Name: users users_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.users
    ADD CONSTRAINT users_pkey PRIMARY KEY (id);


--
-- TOC entry 4886 (class 2606 OID 17943)
-- Name: users users_username_key; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.users
    ADD CONSTRAINT users_username_key UNIQUE (username);


--
-- TOC entry 4895 (class 2606 OID 17997)
-- Name: logs logs_userid_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.logs
    ADD CONSTRAINT logs_userid_fkey FOREIGN KEY (userid) REFERENCES public.users(id) ON DELETE SET NULL;


--
-- TOC entry 4893 (class 2606 OID 17976)
-- Name: operations operations_productid_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.operations
    ADD CONSTRAINT operations_productid_fkey FOREIGN KEY (productid) REFERENCES public.products(id) ON DELETE RESTRICT;


--
-- TOC entry 4894 (class 2606 OID 17981)
-- Name: operations operations_userid_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.operations
    ADD CONSTRAINT operations_userid_fkey FOREIGN KEY (userid) REFERENCES public.users(id) ON DELETE RESTRICT;


-- Completed on 2026-12-23 12:36:45

--
-- PostgreSQL database dump complete
--

\unrestrict 5ehPDhhFyDJhvzbxkjMO4ENNl5qPXpnZxaQf1rMLQEKtrBKXSoEASQ5mTFwpNJx

