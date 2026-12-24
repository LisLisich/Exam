"""Из корня репозитория запустить python Tools/make_visio.py NEW_FOLDER.
Нужны Windows, pywin32 и настольный Microsoft Visio.
"""
import io, re, sys, zipfile
import win32com.client as com
from pathlib import Path
out=Path(sys.argv[1] if len(sys.argv)>1 else 'NewVisio').resolve()
out.mkdir(parents=True,exist_ok=False)
v=com.DispatchEx("Visio.InvisibleApp")
v.AlertResponse=7
def cell(s,k,x):s.CellsU(k).FormulaU=str(x)
def page(w,h):
 global p,H,d
 H=h
 d=v.Documents.Add('')
 p=d.Pages.Item(1)
 for k,x in [('PageWidth',w),('PageHeight',h)]:cell(p.PageSheet,k,x)
def save(n):
 p.Name='Схема '+str(n)
 d.SaveAs(str(out/f'{n:02}.vsdx'))
 p.Export(str(out/f'{n:02}.png'))
 d.Close()
 # Исключить имя пользователя Office из свойств перед публикацией.
 target=out/f'{n:02}.vsdx'
 buf=io.BytesIO()
 with zipfile.ZipFile(target) as z, zipfile.ZipFile(buf,'w',zipfile.ZIP_DEFLATED) as result:
  for name in z.namelist():
   data=z.read(name)
   if name=='docProps/core.xml':
    data=re.sub(br'(<(?:dc:creator|cp:lastModifiedBy)>).*?(</(?:dc:creator|cp:lastModifiedBy)>)',br'\1PM01\2',data,flags=re.S)
   result.writestr(name,data)
 target.write_bytes(buf.getvalue())
def box(x,y,w,h,t='',style='rect',size=13):
 f=p.DrawOval if style in ('oval','black') else p.DrawRectangle
 s=f(x-w/2,H-y-h/2,x+w/2,H-y+h/2)
 cell(s,'LineWeight','1.1 pt')
 cell(s,'LineColor','RGB(25,34,44)')
 cell(s,'FillForegnd','RGB(255,255,255)' if style!='black' else 'RGB(25,34,44)')
 if style=='text':cell(s,'LinePattern',0)
 if style=='round':cell(s,'Rounding','0.13 in')
 if t:
  s.Text=t
  cell(s,'Char.Size',str(size)+' pt')
  cell(s,'Char.Color','RGB(12,20,29)')
  for k in ['LeftMargin','RightMargin','TopMargin','BottomMargin']:cell(s,k,0)
 return s
def line(a,b,c,e,arrow=1,dash=False):
 s=p.DrawLine(a,H-b,c,H-e)
 cell(s,'LineWeight','1 pt')
 cell(s,'LineColor','RGB(25,34,44)')
 if arrow:cell(s,'EndArrow',4)
 if dash:cell(s,'LinePattern',2)
def path(*pts,arrow=1):
 for j,(a,b) in enumerate(zip(pts,pts[1:])):line(*a,*b,arrow if j==len(pts)-2 else 0)
def txt(x,y,w,t,size=12):box(x,y,w,.25,t,'text',size)
def end(x,y):
 box(x,y,.27,.27,'','oval')
 box(x,y,.17,.17,'','black')
def actor(x,y,t):
 box(x,y-.42,.3,.3,'','oval')
 for a,b,c,e in [(0,-.27,0,.2),(-.32,-.13,.32,-.13),(-.26,.5,0,.2),(.26,.5,0,.2)]:line(x+a,y+b,x+c,y+e,0)
 txt(x,y+.72,1.6,t,14)
def diamond(x,y,w,h,t=''):
 path((x,y-h/2),(x+w/2,y),(x,y+h/2),(x-w/2,y),(x,y-h/2),arrow=0)
 if t:txt(x,y,w*.72,t)
try:
 page(9.4,6.6)
 box(4.7,3.3,5.6,6.3)
 txt(4.7,.5,5,'Обучающая система',16)
 actor(.9,2.4,'Учитель')
 actor(8.5,4,'Ученик')
 for y,t in [(1.35,'Создать задание'),(2.55,'Назначить задание'),(3.75,'Выполнить задание'),(4.95,'Проверить работу'),(5.95,'Посмотреть результат')]:
  box(4.7,y,3.5,.82,t,'oval',14)
  if y in (1.35,2.55,4.95):line(1.22,2.27,2.95,y,0)
  else:line(8.18,3.87,6.45,y,0)
 save(9)
 page(11,7.2)
 for x,t in zip([1.3,4.1,6.9,9.7],['Ирина : Консультант','Олег : Кладовщик','Книги : Поставщик','Анна : Бухгалтер']):
  s=box(x,.5,2.35,.55,t,size=12)
  cell(s,'Char.Style',4)
  line(x,.78,x,6.98,0,True)
 for x,a,b in [(1.3,.99,1.6),(4.1,1.35,6.85),(6.9,2,3),(9.7,3.5,4.52),(6.9,4.25,5.2)]:
  box(x,(a+b)/2,.13,b-a)
 for i,(a,b,t) in enumerate([(1.3,4.1,'Заявка на книги'),(4.1,6.9,'Заказ поставщику'),(6.9,4.1,'Счёт'),(4.1,9.7,'Счёт на оплату'),(9.7,6.9,'Оплата'),(6.9,4.1,'Книги и накладная')]):
  y=1.35+i*.73
  sign=1 if b>a else -1
  line(a+sign*.065,y,b-sign*.065,y)
  txt((a+b)/2,y-.2,2.6,f'{i+1}. '+t)
 for y,t in [(5.62,'7. Подписать накладную'),(6.42,'8. Оприходовать книги')]:
  path((4.17,y),(5,y),(5,y+.27),(4.17,y+.27))
  txt(5.58,y-.18,2.8,t)
 save(10)
 for n in (11,12):
  page(10,9.8)
  if n==12:
   box(5,4.9,9.9,9.7)
   for j,t in enumerate(['Клиент','Менеджер','Бухгалтер','Кладовщик']):
    txt(1.25+j*2.5,.3,2.25,t,14)
    if j:line(j*2.5,.05,j*2.5,9.75,0)
   line(.05,.55,9.95,.55,0)
  box(1.25,1,.19,.19,'','black')
  def task(x,y,t):box(x,y,2.12,.6,t,'round')
  task(1.25,1.85,'Выбрать товар')
  line(1.25,1.1,1.25,1.55)
  task(3.75,1.85,'Проверить остаток')
  line(2.31,1.85,2.69,1.85)
  diamond(3.75,2.95,2.15,1,'В наличии?')
  line(3.75,2.15,3.75,2.45)
  task(6.25,2.95,'Отказать в заказе')
  path((4.825,2.95),(5.19,2.95))
  txt(5,2.7,.55,'[нет]',11)
  end(8.75,2.95)
  line(7.31,2.95,8.61,2.95)
  task(3.75,4.05,'Оформить заказ')
  line(3.75,3.45,3.75,3.75)
  txt(4.12,3.6,.59,'[да]',11)
  task(6.25,4.05,'Выставить счёт')
  line(4.81,4.05,5.19,4.05)
  task(1.25,5.12,'Оплатить счёт')
  path((6.25,4.35),(6.25,4.58),(1.25,4.58),(1.25,4.82))
  diamond(1.25,6.18,2.2,1.04,'Срок соблюдён?')
  line(1.25,5.42,1.25,5.66)
  task(3.75,6.18,'Отменить заказ')
  line(2.35,6.18,2.69,6.18)
  txt(2.5,5.95,.56,'[нет]',11)
  end(3.75,7.05)
  line(3.75,6.48,3.75,6.91)
  task(6.25,7.8,'Выписать накладную')
  path((1.25,6.7),(1.25,7.8),(5.19,7.8))
  txt(1.58,7,.54,'[да]',11)
  task(8.75,7.8,'Собрать заказ')
  line(7.31,7.8,7.69,7.8)
  task(8.75,8.95,'Отгрузить товар')
  line(8.75,8.1,8.75,8.65)
  end(6.25,8.95)
  line(7.69,8.95,6.39,8.95)
  save(n)
 page(8.5,10.5)
 def input_output(y,t):
  path((1.15,y-.32),(4.25,y-.32),(3.95,y+.32),(.85,y+.32),(1.15,y-.32),arrow=0)
  txt(2.55,y,2.75,t)
 box(2.55,.47,2,.56,'Начало','round')
 input_output(1.38,'Ввод a, b, c')
 line(2.55,.75,2.55,1.06)
 for j,t in enumerate(['a, b, c > 0?','a + b > c?','a + c > b?','b + c > a?']):
  y=2.6+1.32*j
  diamond(2.55,y,3.25,1,t)
  line(2.55,1.7 if j==0 else y-.82,2.55,y-.5)
  txt(2.94,y+.66,.6,'да')
  txt(4.76,y-.18,1,'нет · '+str([1,3,4,5][j]))
  if not j:
   line(4.175,y,5.3,y)
   box(6.6,y,2.6,.65,'Ошибка ввода')
   path((6.6,y+.325),(6.6,9.39),(2.55,9.39),arrow=0)
  else:line(4.175,y,5.3,y)
 box(5.3,5.24,.012,2.66)
 line(5.3,6.56,5.3,7.33)
 box(5.3,7.75,2.45,.84,'Треугольник нельзя\nпостроить')
 line(5.3,8.17,5.3,9.39)
 line(2.55,7.06,2.55,7.33)
 box(2.55,7.75,2.94,.84,'p = (a + b + c) / 2\nS = √(p(p−a)(p−b)(p−c))','rect',12)
 txt(1.77,7.18,.85,'путь 2',11)
 input_output(8.91,'Вывод S')
 line(2.55,8.17,2.55,8.59)
 box(2.55,9.98,2,.56,'Конец','round')
 line(2.55,9.23,2.55,9.7)
 save(21)
finally:v.Quit()
