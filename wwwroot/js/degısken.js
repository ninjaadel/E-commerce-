const student1 = "Adaa Yılmaz";
const studet1_birthDate = "2012";
const student1_note = { math: 70, turk: 40, eng: 60 };
const yas = 2025 - parseInt(studet1_birthDate);
console.log(student1 + " yaşı: " + yas);

const student2 = "mehmet yılmaz";
const student2_birthDate = "2008";
const student2_note = { math: 65, turk: 100, eng: 60 };

const student1_basarı =
  (student1_note.math + student1_note.turk + student1_note.eng) / 3 >= 50
    ? "başarılı"
    : "başarısız";
console.log(student1 + " başarı durumu: " + student1_basarı);
