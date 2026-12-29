window.loanDownload=(name,mime,base64)=>{
 const bytes=Uint8Array.from(atob(base64), c=>c.charCodeAt(0));
 const url=URL.createObjectURL(new Blob([bytes],{type:mime}));
 const a=document.createElement('a');a.href=url;a.download=name;a.click();setTimeout(()=>URL.revokeObjectURL(url),1000);
};
