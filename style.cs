* {
  margin: 0;
  padding: 0;
  box-sizing: border-box;
  font-family: 'Inter', sans-serif;
}

body {
  background: #0f172a;
  color: #e2e8f0;
  line-height: 1.6;
}

/* HERO */
.hero {
  text-align: center;
  padding: 100px 20px;
  background: linear-gradient(135deg, #1e293b, #0f172a);
}

.hero h1 {
  font-size: 3rem;
}

.hero p {
  margin: 10px 0 20px;
  color: #94a3b8;
}

.btn {
  display: inline-block;
  padding: 10px 20px;
  background: #38bdf8;
  color: #0f172a;
  text-decoration: none;
  border-radius: 8px;
  font-weight: bold;
}

.btn:hover {
  background: #0ea5e9;
}

/* SECTIONS */
section {
  padding: 60px 20px;
  max-width: 800px;
  margin: auto;
}

h2 {
  margin-bottom: 20px;
  color: #38bdf8;
}

/* SKILLS */
.skill-list span {
  display: inline-block;
  background: #1e293b;
  padding: 8px 12px;
  margin: 5px;
  border-radius: 6px;
}

/* PROJECTS */
.project-card {
  background: #1e293b;
  padding: 20px;
  margin-bottom: 15px;
  border-radius: 10px;
  transition: 0.3s;
}

.project-card:hover {
  transform: translateY(-5px);
  background: #334155;
}

/* CONTACT */
.contact {
  text-align: center;
}

/* FOOTER */
footer {
  text-align: center;
  padding: 20px;
  background: #1e293b;
  margin-top: 40px;
}

html {
  scroll-behavior: smooth;
}

.project-card {
  background: #1e293b;
  padding: 20px;
  margin-bottom: 20px;
  border-radius: 12px;
  transition: 0.3s;
}

.project-card:hover {
  transform: translateY(-5px);
}

.project-card img {
  width: 100%;
  border-radius: 10px;
  margin-bottom: 10px;
}

.project-card a {
  display: inline-block;
  margin-top: 10px;
  color: #38bdf8;
  text-decoration: none;
  font-weight: bold;
}

.project-card a:hover {
  text-decoration: underline;
}