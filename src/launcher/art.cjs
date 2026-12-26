// SPDX-License-Identifier: GPL-3.0-or-later
// Original geometric UI assets. No reference image, glyph or system font input.
'use strict'
const z=require('zlib'),ok=require('assert/strict'),p=require('path')
const lines={
 'applications-system':'M8 16H56M8 32H56M8 48H56M18 10V22M44 26V38M24 42V54',
 'back-icon':'M24 14L6 32L24 50M6 32H40Q54 32 54 50',
 'desktop-mode':'M6 10H58V44H6ZM32 44V54M18 54H46',
 'drive-cdrom':'M8 12H56V52H8ZM16 24H48M42 42H46',
 exit:'M30 10H10V54H30M24 32H57M44 19L57 32L44 45',
 'game-list':'M10 14H14M10 32H14M10 50H14M25 14H54M25 32H54M25 50H54',
 'media-cdrom':'M32 6A26 26 0 1 1 32 58A26 26 0 1 1 32 6M32 26A6 6 0 1 1 32 38A6 6 0 1 1 32 26',
 'start-bios':'M14 14H50V50H14ZM24 6V14M40 6V14M24 50V58M40 50V58M6 24H14M6 40H14M50 24H58M50 40H58M27 23L41 32L27 41Z',
 'start-file':'M12 6H38L52 20V58H12ZM38 6V20H52M26 26L40 35L26 44Z'
}
const alphabet={A:'25755',B:'65656',C:'34443',D:'65556',E:'74647',F:'74644',G:'34553',H:'55755',I:'72227',J:'11152',K:'55655',L:'44447',M:'57755',N:'57775',O:'25552',P:'65644',R:'65655',S:'34216',T:'72222',U:'55557',W:'55572',X:'55255',Y:'55222','-':'00700'}
function svg(n,flag){
 let w=64,body
 if(flag||n==='AppBanner'){
  const str=flag?n==='Other'?'OTHER':n:'LINK'
  w=flag?104:420
  const scale=flag?3:10
  let rects=''
  for(let i=0;i<str.length;i++){
   const glyph=alphabet[str[i]];ok(glyph,str)
   for(let y=0;y<5;y++)for(let x=0;x<3;x++)if(glyph[y]&(4>>x))rects+='M'+(i*4+x)+' '+y+'h1v1h-1Z'
  }
  body='<rect x="1" y="1" width="'+(w-2)+'" height="62" rx="9" fill="#233552"/><path fill="#a6f5e6" transform="translate('+((w-scale*(str.length*4-1))/2)+' '+((64-scale*5)/2)+') scale('+scale+')" d="'+rects+'"/>'
 }else if(/^star-[0-5]$/.test(n)){
  body=Array.from({length:5},(_,j)=>'<rect x="'+(3+j*12)+'" y="'+(44-8*j)+'" width="9" height="'+(10+j*8)+'" fill="'+(j<+n.slice(-1)?'#f3c452':'#69758b')+'"/>').join('')
 }else{ok(lines[n],n);body='<path d="'+lines[n]+'" fill="none" stroke="#fff" stroke-width="4" stroke-linejoin="round" stroke-linecap="round"/>'}
 return Buffer.from('<svg xmlns="http://www.w3.org/2000/svg" width="'+w+'" height="64" viewBox="0 0 '+w+' 64">'+body+'</svg>')
}
function png(n){
 const w=128,h=n==='cover-placeholder'?176:128
 const u=i=>{let b=Buffer.alloc(4);b.writeUInt32BE(i);return b}
 const chunk=(t,b)=>{const r=Buffer.concat([Buffer.from(t),b]);return Buffer.concat([u(b.length),r,u(z.crc32(r))])}
 let pixels=Buffer.alloc(h*(1+w*3))
 for(let j=0;j<h;j++)for(let i=0;i<w;i++){
  const x=i-64,y=j-h/2
  const accent=n==='no-save'?Math.abs(x+y)<5&&Math.abs(x)<36:Math.abs(Math.abs(x)+Math.abs(y)-38)<6||Math.abs(x)+Math.abs(y)<10
  pixels.writeUIntBE(accent?0x82ead8:0x203551,1+j*(1+w*3)+i*3,3)
 }
 return Buffer.concat([Buffer.from('89504e470d0a1a0a','hex'),chunk('IHDR',Buffer.concat([u(w),u(h),Buffer.from([8,2,0,0,0])])),chunk('IDAT',z.deflateSync(pixels)),chunk('IEND',Buffer.alloc(0))])
}
module.exports=k=>k.endsWith('.svg')?svg(p.basename(k,'.svg'),k.includes('/flags/')):png(p.basename(k,'.png'))
